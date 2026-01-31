# Openfort Unity Integration - Demo Project

This Unity project demonstrates native blockchain wallet integration using Openfort SDK with Firebase Authentication. Players get embedded wallets automatically on login with zero friction.

## Features

- Native C# SDK integration (no webviews)
- Firebase Email/Password authentication
- Automatic wallet creation on login
- Wallet display UI with copy functionality
- Cross-platform support (PC, Mobile, Console, WebGL)
- No seed phrases required

## Prerequisites

Before you begin, ensure you have:

1. **Unity Editor** - Version 2021.3 LTS or later (2022.3 LTS recommended)
2. **Openfort Account** - Sign up at [openfort.io](https://openfort.io)
3. **Firebase Project** - Create at [Firebase Console](https://console.firebase.google.com)
4. **Git** - For package installation
5. **Code Editor** - Visual Studio, VS Code, or Rider

## Project Structure

```
UnityProject/
├── Assets/
│   ├── Scripts/
│   │   ├── Managers/
│   │   │   ├── OpenfortManager.cs    # Openfort SDK wrapper
│   │   │   └── AuthManager.cs        # Firebase auth handler
│   │   ├── UI/
│   │   │   ├── WalletDisplay.cs      # Wallet info display
│   │   │   ├── LoginController.cs    # Login form handling
│   │   │   └── MainMenuController.cs # Main menu logic
│   │   └── GameManager.cs            # Game state management
│   ├── Scenes/
│   │   └── MainScene.unity           # Demo scene
│   ├── Prefabs/
│   │   ├── Managers.prefab           # Manager objects
│   │   └── UI/                       # UI prefabs
│   └── Resources/
│       └── OpenfortConfig.asset      # Configuration
├── Packages/
│   └── manifest.json                 # Package dependencies
└── ProjectSettings/
    └── ...                           # Unity settings
```

## Quick Start

### 1. Clone the Repository

```bash
git clone https://github.com/your-username/openfort-unity-demo.git
cd openfort-unity-demo/UnityProject
```

### 2. Open in Unity

- Open Unity Hub
- Click "Add" and navigate to the UnityProject folder
- Open the project with Unity 2021.3+

### 3. Install Openfort SDK

In Unity:
1. Go to **Window > Package Manager**
2. Click **+** > **Add package from git URL**
3. Enter: `https://github.com/openfort-xyz/openfort-unity.git`
4. Wait for installation

### 4. Install Firebase SDK

1. Download Firebase Unity SDK from [Firebase Console](https://firebase.google.com/docs/unity/setup)
2. In Unity, go to **Assets > Import Package > Custom Package**
3. Import `FirebaseAuth.unitypackage`
4. Import `FirebaseCore.unitypackage`

### 5. Add Firebase Configuration

1. In Firebase Console, go to Project Settings
2. Register your Unity app (Android/iOS)
3. Download configuration files:
   - `google-services.json` (Android)
   - `GoogleService-Info.plist` (iOS)
4. Place files in `Assets/` folder

### 6. Configure Openfort

1. Go to [Openfort Dashboard](https://dashboard.openfort.io)
2. Create a new project
3. Go to Settings > API Keys
4. Copy your **Publishable Key** (starts with `pk_`)
5. In Unity, find the `Managers` object in the scene
6. Paste the key into the `OpenfortManager` component

### 7. Run the Demo

1. Open `Assets/Scenes/MainScene`
2. Press Play
3. Create an account with email/password
4. Watch the wallet appear automatically!

## Configuration Reference

### OpenfortManager Settings

| Field | Description | Example |
|-------|-------------|---------|
| Publishable Key | Your Openfort publishable API key | `pk_live_xxxxx` |

### AuthManager Settings

| Field | Description | Default |
|-------|-------------|---------|
| (None) | Firebase configures automatically | - |

### WalletDisplay Settings

| Field | Description |
|-------|-------------|
| Address Text | TextMeshPro text for wallet address |
| Status Text | TextMeshPro text for status display |
| Copy Button | Button to copy address to clipboard |
| Wallet Panel | Parent panel to show/hide |
| Loading Indicator | Spinner/loading animation |

## Scripts Overview

### OpenfortManager.cs
Core Openfort SDK wrapper using singleton pattern.

```csharp
// Initialize is automatic on Awake
// Create wallet after auth:
await OpenfortManager.Instance.CreateEmbeddedWallet(idToken);

// Check status:
if (OpenfortManager.Instance.IsWalletReady)
{
    string address = OpenfortManager.Instance.WalletAddress;
}
```

### AuthManager.cs
Firebase authentication handler.

```csharp
// Sign in:
bool success = await AuthManager.Instance.SignInWithEmail(email, password);

// Create account:
bool success = await AuthManager.Instance.CreateAccount(email, password);

// Sign out:
AuthManager.Instance.SignOut();
```

### WalletDisplay.cs
UI component for displaying wallet information.

```csharp
// Automatic updates via events
// Manual refresh:
walletDisplay.UpdateDisplay();
```

### GameManager.cs
Central game state controller.

```csharp
// Check if player can play:
if (GameManager.Instance.IsPlayerReady)
{
    // Player is authenticated with wallet
}
```

## Building for Different Platforms

### PC (Windows/Mac/Linux)
- Standard build process
- No additional configuration needed

### Android
1. Ensure `google-services.json` is in Assets
2. Set package name to match Firebase config
3. Build Settings > Android > Build

### iOS
1. Ensure `GoogleService-Info.plist` is in Assets
2. Set bundle ID to match Firebase config
3. Build Settings > iOS > Build
4. Open Xcode project and configure signing

### WebGL
1. Set compression format to Gzip or Brotli
2. Ensure CORS is configured on your server
3. Build Settings > WebGL > Build

### Console (Xbox/PlayStation/Switch)
- Requires platform-specific dev kit
- Contact Openfort for console integration support

## Troubleshooting

### "Openfort namespace not found"
- Ensure package installed via Package Manager
- Check Packages/manifest.json for entry
- Try reimporting the package

### "Firebase not initialized"
- Verify config files are in Assets folder
- Check console for Firebase initialization errors
- Ensure Firebase packages are imported

### "Wallet creation failed"
- Verify publishable key is correct
- Check internet connection
- Look at console for detailed error message

### "Build errors on Android"
- Run Assets > External Dependency Manager > Android Resolver > Force Resolve
- Update Gradle version in Player Settings

### "Build errors on iOS"
- Ensure CocoaPods is installed
- Run pod install in the Xcode project directory
- Check minimum iOS version (11.0+)

## Extending the Project

### Adding Social Sign-In

```csharp
// In AuthManager.cs, add Google sign-in:
public async Task<bool> SignInWithGoogle()
{
    // Use Firebase Google Auth
    var credential = GoogleAuthProvider.GetCredential(googleIdToken, null);
    var result = await _auth.SignInWithCredentialAsync(credential);

    string idToken = await result.User.TokenAsync(true);
    return await OpenfortManager.Instance.CreateEmbeddedWallet(idToken);
}
```

### Adding NFT Display

```csharp
// Fetch player's NFTs from Openfort:
var assets = await OpenfortManager.Instance.GetWalletAssets();
foreach (var nft in assets.NFTs)
{
    // Display in UI
}
```

### Implementing Session Keys
See Video 5 in the series for session key implementation.

## Related Resources

- [Openfort Unity Documentation](https://openfort.io/docs/libraries/unity)
- [Firebase Unity Setup](https://firebase.google.com/docs/unity/setup)
- [Account Abstraction Explained](https://openfort.io/docs/overview)
- [Video Tutorial Series](https://youtube.com/playlist/xxx)

## License

This demo project is MIT licensed. Use it as a starting point for your game.

## Support

- [Openfort Discord](https://discord.gg/openfort)
- [GitHub Issues](https://github.com/your-username/openfort-unity-demo/issues)
- [Video Comments](https://youtube.com/xxx)

---

**Next Steps:** Check out Video 5 for Session Keys implementation, enabling gasless and popup-free transactions in your game.
