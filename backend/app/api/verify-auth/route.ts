import { NextRequest, NextResponse } from "next/server";
import { initializeApp, getApps, cert } from "firebase-admin/app";
import { getAuth } from "firebase-admin/auth";
import Openfort from "@openfort/openfort-node";
import { z } from "zod";

/**
 * Verify Auth API Route
 *
 * This endpoint verifies Firebase ID tokens from your Unity game client
 * and returns the associated Openfort player information.
 *
 * Use this for:
 * - Validating client authentication on your game server
 * - Getting player wallet info for server-side operations
 * - Gating protected game actions
 *
 * Flow:
 * 1. Unity client authenticates with Firebase
 * 2. Client gets ID token from Firebase
 * 3. Client sends ID token to this endpoint
 * 4. Server verifies token and returns player/wallet info
 */

// Initialize Firebase Admin if not already initialized
if (!getApps().length) {
  // Option 1: Using service account file
  if (process.env.FIREBASE_SERVICE_ACCOUNT_PATH) {
    // eslint-disable-next-line @typescript-eslint/no-var-requires
    const serviceAccount = require(process.env.FIREBASE_SERVICE_ACCOUNT_PATH);
    initializeApp({
      credential: cert(serviceAccount),
    });
  }
  // Option 2: Using environment variables (for deployment platforms)
  else if (
    process.env.FIREBASE_PROJECT_ID &&
    process.env.FIREBASE_CLIENT_EMAIL &&
    process.env.FIREBASE_PRIVATE_KEY
  ) {
    initializeApp({
      credential: cert({
        projectId: process.env.FIREBASE_PROJECT_ID,
        clientEmail: process.env.FIREBASE_CLIENT_EMAIL,
        privateKey: process.env.FIREBASE_PRIVATE_KEY.replace(/\\n/g, "\n"),
      }),
    });
  } else {
    console.warn(
      "[verify-auth] Firebase Admin not configured. Set FIREBASE_SERVICE_ACCOUNT_PATH or individual env vars."
    );
  }
}

// Initialize Openfort client
const openfort = new Openfort(process.env.OPENFORT_SECRET_KEY!);

// Request validation schema
const VerifyAuthSchema = z.object({
  // Firebase ID token from client
  idToken: z.string().min(1, "ID token is required"),

  // Optional: Create wallet if player doesn't exist
  createIfNotExists: z.boolean().optional().default(false),
});

// Response types
interface VerifyAuthResponse {
  success: boolean;
  verified: boolean;
  user: {
    uid: string;
    email: string | null;
    emailVerified: boolean;
  };
  player: {
    id: string;
    walletAddress: string;
    chainId: number;
  } | null;
}

interface ErrorResponse {
  success: false;
  error: string;
  code: string;
}

/**
 * POST /api/verify-auth
 *
 * Verifies a Firebase ID token and returns associated Openfort player info.
 */
export async function POST(
  request: NextRequest
): Promise<NextResponse<VerifyAuthResponse | ErrorResponse>> {
  try {
    // Parse and validate request body
    const body = await request.json();
    const validationResult = VerifyAuthSchema.safeParse(body);

    if (!validationResult.success) {
      return NextResponse.json(
        {
          success: false,
          error: validationResult.error.errors[0].message,
          code: "VALIDATION_ERROR",
        },
        { status: 400 }
      );
    }

    const { idToken, createIfNotExists } = validationResult.data;

    console.log("[verify-auth] Verifying ID token...");

    // Verify Firebase ID token
    let decodedToken;
    try {
      decodedToken = await getAuth().verifyIdToken(idToken);
    } catch (verifyError) {
      console.error("[verify-auth] Token verification failed:", verifyError);

      return NextResponse.json(
        {
          success: false,
          error: "Invalid or expired authentication token",
          code: "INVALID_TOKEN",
        },
        { status: 401 }
      );
    }

    const { uid, email, email_verified } = decodedToken;
    console.log(`[verify-auth] Token verified for user: ${uid}`);

    // Look up Openfort player by Firebase UID
    let player = null;
    let walletAddress = null;
    let chainId = parseInt(process.env.DEFAULT_CHAIN_ID || "80002");

    try {
      // Search for existing player with this Firebase UID
      const players = await openfort.players.list({ limit: 100 });
      player = players.data.find((p) => p.metadata?.firebaseUid === uid);

      if (player) {
        // Get player's wallet
        const accounts = await openfort.accounts.list({ player: player.id });
        const account = accounts.data[0];

        if (account) {
          walletAddress = account.address;
          chainId = account.chainId;
        }

        console.log(
          `[verify-auth] Found existing player: ${player.id}, wallet: ${walletAddress}`
        );
      } else if (createIfNotExists) {
        // Create new player and wallet
        console.log("[verify-auth] Creating new player...");

        player = await openfort.players.create({
          name: email || `Player_${uid.substring(0, 8)}`,
          metadata: {
            firebaseUid: uid,
            email: email || undefined,
            createdVia: "verify-auth-api",
            createdAt: new Date().toISOString(),
          },
        });

        const account = await openfort.accounts.create({
          player: player.id,
          chainId,
        });

        walletAddress = account.address;
        console.log(
          `[verify-auth] Created player: ${player.id}, wallet: ${walletAddress}`
        );
      } else {
        console.log("[verify-auth] No player found and createIfNotExists=false");
      }
    } catch (openfortError) {
      console.error("[verify-auth] Openfort error:", openfortError);
      // Continue - auth is still verified, just no player info
    }

    return NextResponse.json({
      success: true,
      verified: true,
      user: {
        uid,
        email: email || null,
        emailVerified: email_verified || false,
      },
      player: player
        ? {
            id: player.id,
            walletAddress: walletAddress || "",
            chainId,
          }
        : null,
    });
  } catch (error) {
    console.error("[verify-auth] Error:", error);

    return NextResponse.json(
      {
        success: false,
        error: "Authentication verification failed",
        code: "INTERNAL_ERROR",
      },
      { status: 500 }
    );
  }
}

/**
 * OPTIONS /api/verify-auth
 *
 * Handle CORS preflight requests from Unity WebGL builds.
 */
export async function OPTIONS(): Promise<NextResponse> {
  return new NextResponse(null, {
    status: 200,
    headers: {
      "Access-Control-Allow-Origin": "*", // Configure for your domain in production
      "Access-Control-Allow-Methods": "POST, OPTIONS",
      "Access-Control-Allow-Headers": "Content-Type, Authorization",
      "Access-Control-Max-Age": "86400",
    },
  });
}
