import { NextRequest, NextResponse } from "next/server";
import Openfort from "@openfort/openfort-node";
import { z } from "zod";

/**
 * Pregenerate Wallet API Route
 *
 * This endpoint creates an Openfort wallet for a user BEFORE they log into the game.
 * Use this pattern for:
 * - Free-to-play games where instant play is critical
 * - Games that airdrop starter NFTs
 * - Server-authoritative games (MMOs, etc.)
 *
 * Flow:
 * 1. User creates account (Firebase/your auth)
 * 2. Your server calls this endpoint with the user ID
 * 3. Wallet is created and associated with the user
 * 4. When user opens game, wallet is immediately available
 */

// Initialize Openfort client with secret key
const openfort = new Openfort(process.env.OPENFORT_SECRET_KEY!);

// Request validation schema
const PregenerateWalletSchema = z.object({
  // Unique user identifier from your auth system (Firebase UID, etc.)
  userId: z.string().min(1, "User ID is required"),

  // Optional: External ID for your own tracking
  externalId: z.string().optional(),

  // Optional: Custom metadata to store with the player
  metadata: z
    .object({
      email: z.string().email().optional(),
      username: z.string().optional(),
      referralCode: z.string().optional(),
    })
    .optional(),
});

// Response types
interface PregenerateWalletResponse {
  success: boolean;
  playerId: string;
  walletAddress: string;
  chainId: number;
  createdAt: string;
}

interface ErrorResponse {
  success: false;
  error: string;
  code: string;
}

/**
 * POST /api/pregenerate-wallet
 *
 * Creates a wallet for a user before they access the game client.
 */
export async function POST(
  request: NextRequest
): Promise<NextResponse<PregenerateWalletResponse | ErrorResponse>> {
  try {
    // Parse and validate request body
    const body = await request.json();
    const validationResult = PregenerateWalletSchema.safeParse(body);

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

    const { userId, externalId, metadata } = validationResult.data;

    console.log(`[pregenerate-wallet] Creating wallet for user: ${userId}`);

    // Check if player already exists
    try {
      const existingPlayers = await openfort.players.list({
        // Search by the external reference we'll set
        limit: 1,
      });

      // Note: In production, you'd want to search by a unique identifier
      // This is simplified for the demo
      const existingPlayer = existingPlayers.data.find(
        (p) => p.metadata?.firebaseUid === userId
      );

      if (existingPlayer) {
        console.log(
          `[pregenerate-wallet] Player already exists: ${existingPlayer.id}`
        );

        // Get the player's wallet address
        const accounts = await openfort.accounts.list({
          player: existingPlayer.id,
        });

        const walletAddress = accounts.data[0]?.address;

        if (walletAddress) {
          return NextResponse.json({
            success: true,
            playerId: existingPlayer.id,
            walletAddress,
            chainId: parseInt(process.env.DEFAULT_CHAIN_ID || "80002"),
            createdAt: existingPlayer.createdAt
              ? new Date(existingPlayer.createdAt * 1000).toISOString()
              : new Date().toISOString(),
          });
        }
      }
    } catch (listError) {
      // Player doesn't exist, continue to create
      console.log(`[pregenerate-wallet] No existing player found, creating new`);
    }

    // Create new player in Openfort
    const player = await openfort.players.create({
      name: metadata?.username || `Player_${userId.substring(0, 8)}`,
      metadata: {
        firebaseUid: userId,
        externalId: externalId || undefined,
        email: metadata?.email || undefined,
        createdVia: "pregenerate-wallet-api",
        createdAt: new Date().toISOString(),
      },
    });

    console.log(`[pregenerate-wallet] Player created: ${player.id}`);

    // Create account (wallet) for the player
    const chainId = parseInt(process.env.DEFAULT_CHAIN_ID || "80002");

    const account = await openfort.accounts.create({
      player: player.id,
      chainId,
      // Using default account factory for smart contract wallet
    });

    console.log(
      `[pregenerate-wallet] Wallet created: ${account.address} on chain ${chainId}`
    );

    return NextResponse.json({
      success: true,
      playerId: player.id,
      walletAddress: account.address,
      chainId,
      createdAt: new Date().toISOString(),
    });
  } catch (error) {
    console.error("[pregenerate-wallet] Error:", error);

    // Handle Openfort-specific errors
    if (error instanceof Error) {
      // Check for common error types
      if (error.message.includes("already exists")) {
        return NextResponse.json(
          {
            success: false,
            error: "A wallet already exists for this user",
            code: "WALLET_EXISTS",
          },
          { status: 409 }
        );
      }

      if (error.message.includes("rate limit")) {
        return NextResponse.json(
          {
            success: false,
            error: "Too many requests. Please try again later",
            code: "RATE_LIMITED",
          },
          { status: 429 }
        );
      }

      if (error.message.includes("unauthorized") || error.message.includes("invalid key")) {
        return NextResponse.json(
          {
            success: false,
            error: "Server configuration error",
            code: "AUTH_ERROR",
          },
          { status: 500 }
        );
      }
    }

    return NextResponse.json(
      {
        success: false,
        error: "Failed to create wallet. Please try again",
        code: "INTERNAL_ERROR",
      },
      { status: 500 }
    );
  }
}

/**
 * GET /api/pregenerate-wallet?userId=xxx
 *
 * Checks if a wallet exists for a user without creating one.
 */
export async function GET(
  request: NextRequest
): Promise<NextResponse<PregenerateWalletResponse | ErrorResponse>> {
  try {
    const { searchParams } = new URL(request.url);
    const userId = searchParams.get("userId");

    if (!userId) {
      return NextResponse.json(
        {
          success: false,
          error: "User ID is required",
          code: "VALIDATION_ERROR",
        },
        { status: 400 }
      );
    }

    console.log(`[pregenerate-wallet] Checking wallet for user: ${userId}`);

    // Search for existing player
    const players = await openfort.players.list({ limit: 100 });
    const player = players.data.find((p) => p.metadata?.firebaseUid === userId);

    if (!player) {
      return NextResponse.json(
        {
          success: false,
          error: "No wallet found for this user",
          code: "NOT_FOUND",
        },
        { status: 404 }
      );
    }

    // Get player's accounts
    const accounts = await openfort.accounts.list({ player: player.id });
    const account = accounts.data[0];

    if (!account) {
      return NextResponse.json(
        {
          success: false,
          error: "Player exists but no wallet found",
          code: "NO_WALLET",
        },
        { status: 404 }
      );
    }

    return NextResponse.json({
      success: true,
      playerId: player.id,
      walletAddress: account.address,
      chainId: account.chainId,
      createdAt: player.createdAt
        ? new Date(player.createdAt * 1000).toISOString()
        : new Date().toISOString(),
    });
  } catch (error) {
    console.error("[pregenerate-wallet] GET Error:", error);

    return NextResponse.json(
      {
        success: false,
        error: "Failed to check wallet status",
        code: "INTERNAL_ERROR",
      },
      { status: 500 }
    );
  }
}
