# Openfort Unity Integration

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)
[![Unity](https://img.shields.io/badge/Unity-2021.3%2B-blue.svg)](https://unity.com/)
[![Openfort](https://img.shields.io/badge/Openfort-SDK-orange.svg)](https://openfort.xyz)

Integración nativa de wallets blockchain en juegos de Unity usando Openfort SDK con autenticación Firebase. Los jugadores obtienen wallets embebidas automáticamente al hacer login — sin frases semilla, sin webviews, sin fricción.

## 🎥 Video Tutorial

Este repositorio acompaña el video tutorial de CodaLabs:

<a href="https://www.youtube.com/watch?v=5Mn07VPx9wQ">
  <img src="https://img.youtube.com/vi/5Mn07VPx9wQ/maxresdefault.jpg" alt="Openfort Unity SDK Tutorial" width="600">
</a>

▶️ **[Ver en YouTube: Openfort Unity SDK - Wallets Blockchain en Juegos](https://www.youtube.com/watch?v=5Mn07VPx9wQ)**

## ✨ Características

- 🎮 **SDK Nativo de C#** — Sin webviews, sin puentes de JavaScript
- 🔐 **Autenticación Firebase** — Email/Password (extensible a Google, Apple, etc.)
- 👛 **Wallets Automáticas** — Creación invisible al hacer login
- 📱 **Multiplataforma** — PC, móvil, consola y WebGL
- 🪶 **Ligero** — Solo 2MB vs 40MB de soluciones con webview
- 🚫 **Sin Seed Phrases** — Cero fricción para jugadores

## 🏗️ Arquitectura

```mermaid
flowchart LR
    subgraph Unity["🎮 Unity Game"]
        UI[Login UI]
        AM[AuthManager]
        OM[OpenfortManager]
        WD[WalletDisplay]
    end
    
    subgraph External["☁️ External Services"]
        FB[(Firebase Auth)]
        OF[(Openfort API)]
    end
    
    UI -->|email/password| AM
    AM -->|authenticate| FB
    FB -->|ID Token| AM
    AM -->|token| OM
    OM -->|create wallet| OF
    OF -->|wallet address| OM
    OM -->|update| WD
```

## 🔄 Flujo de Autenticación

```mermaid
sequenceDiagram
    participant P as 👤 Player
    participant U as 🎮 Unity
    participant F as 🔥 Firebase
    participant O as 🏰 Openfort
    
    P->>U: Click "Login"
    U->>F: SignInWithEmail(email, password)
    F-->>U: Firebase User + ID Token
    U->>O: AuthenticateWithThirdParty(token)
    O-->>O: Create Embedded Wallet
    O-->>U: Wallet Address
    U-->>P: Show Wallet in UI
    
    Note over P,O: Player now has blockchain wallet!
```

## 📁 Estructura del Proyecto

```
openfort-unity-integration/
├── UnityProject/
│   ├── Assets/
│   │   └── Scripts/
│   │       ├── OpenfortManager.cs    # SDK wrapper (singleton)
│   │       ├── AuthManager.cs        # Firebase auth handler
│   │       ├── WalletDisplay.cs      # UI para wallet
│   │       ├── LoginController.cs    # Formulario de login
│   │       └── GameManager.cs        # Estado del juego
│   └── README.md
├── backend/
│   ├── app/
│   │   └── api/
│   │       └── wallet/
│   │           └── route.ts          # API para wallets pregeneradas
│   ├── package.json
│   └── .env.example
├── LICENSE
└── README.md
```

## 🚀 Quick Start

### Prerrequisitos

- Unity 2021.3 LTS o superior
- Cuenta en [Openfort](https://openfort.io)
- Proyecto en [Firebase Console](https://console.firebase.google.com)
- Git instalado

### 1. Clonar el Repositorio

```bash
git clone https://github.com/CodaLabs-xyz/openfort-unity-integration.git
cd openfort-unity-integration/UnityProject
```

### 2. Abrir en Unity

1. Abre Unity Hub
2. Click en "Add" → navega a la carpeta `UnityProject`
3. Abre el proyecto con Unity 2021.3+

### 3. Instalar Dependencias

#### Git LFS (obligatorio)
```bash
# macOS
brew install git-lfs

# Windows
# Descarga de https://git-lfs.github.io
```

#### UniTask (en Unity Package Manager)
```
https://github.com/Cysharp/UniTask.git?path=src/UniTask/Assets/Plugins/UniTask
```

#### Openfort SDK (en Unity Package Manager)
```
https://github.com/openfort-xyz/openfort-csharp-unity.git?path=/src/Packages/OpenfortSDK
```

#### Firebase SDK
1. Descarga desde [Firebase Unity SDK](https://firebase.google.com/docs/unity/setup)
2. Importa `FirebaseAuth.unitypackage`

### 4. Configurar

#### Firebase
1. Crea proyecto en Firebase Console
2. Activa Authentication → Email/Password
3. Descarga `google-services.json` (Android) y/o `GoogleService-Info.plist` (iOS)
4. Coloca los archivos en `Assets/`

#### Openfort
1. Crea proyecto en [Openfort Dashboard](https://dashboard.openfort.io)
2. Ve a Settings → API Keys
3. Copia tu **Publishable Key** (`pk_...`)
4. Copia tu **Shield Publishable Key**
5. Pega las claves en el componente `OpenfortManager` en Unity

### 5. Ejecutar

1. Abre la escena principal
2. Presiona Play
3. Crea una cuenta con email/password
4. ¡La wallet aparece automáticamente! 🎉

## 📊 Comparación: Nativo vs Webview

```mermaid
xychart-beta
    title "Tamaño del Build (MB)"
    x-axis ["Openfort Native", "Webview Solution"]
    y-axis "Megabytes" 0 --> 50
    bar [2, 40]
```

| Aspecto | Openfort Nativo | Webview |
|---------|-----------------|---------|
| Tamaño | ~2 MB | ~40 MB |
| Performance | C# nativo | Bridge JS |
| iOS App Store | ✅ Sin problemas | ⚠️ Posible rechazo |
| Consolas | ✅ Soportado | ❌ No funciona |
| Debugging | Stack traces C# | Caos multi-runtime |

## 🔧 Wallets Pregeneradas (Backend)

Para juegos free-to-play donde quieras que la wallet exista antes del primer login:

```mermaid
flowchart LR
    subgraph Backend["🖥️ Tu Backend"]
        API[API Route]
    end
    
    subgraph Services["☁️ Services"]
        OF[(Openfort)]
        DB[(Database)]
    end
    
    API -->|Create Wallet| OF
    OF -->|Wallet Address| API
    API -->|Store| DB
    
    subgraph Game["🎮 Unity"]
        Login[Player Login]
    end
    
    Login -->|Fetch Wallet| API
```

### Configurar Backend

```bash
cd backend
cp .env.example .env
# Edita .env con tu OPENFORT_SECRET_KEY
npm install
npm run dev
```

## 📚 API Reference

### OpenfortManager

```csharp
// Singleton access
OpenfortManager.Instance

// Properties
bool IsWalletReady
string WalletAddress

// Methods
async UniTask<bool> AuthenticateWithThirdParty(string token)

// Events
event Action<string> OnWalletCreated
event Action<string> OnWalletError
```

### AuthManager

```csharp
// Singleton access
AuthManager.Instance

// Properties
bool IsLoggedIn
FirebaseUser CurrentUser

// Methods
async UniTask<bool> SignInWithEmail(string email, string password)
async UniTask<bool> CreateAccount(string email, string password)
void SignOut()

// Events
event Action<FirebaseUser> OnAuthStateChanged
event Action<string> OnAuthError
```

## 🎯 Plataformas Soportadas

| Plataforma | Estado | Notas |
|------------|--------|-------|
| Windows | ✅ | Unity 2021.3+ |
| macOS | ✅ | Unity 2021.3+ |
| Linux | ✅ | Unity 2021.3+ |
| Android | ✅ | API 21+ |
| iOS | ✅ | iOS 11+ |
| WebGL | ✅ | Con limitaciones |
| Xbox | 🔶 | Contactar Openfort |
| PlayStation | 🔶 | Contactar Openfort |
| Switch | 🔶 | Contactar Openfort |

## 🐛 Troubleshooting

<details>
<summary><b>Error: "Openfort namespace not found"</b></summary>

- Verifica que el paquete esté instalado en Package Manager
- Revisa `Packages/manifest.json`
- Reimporta el paquete

</details>

<details>
<summary><b>Error: "Firebase not initialized"</b></summary>

- Verifica que los archivos de config estén en `Assets/`
- Revisa la consola para errores de inicialización
- Asegúrate de importar FirebaseAuth y FirebaseCore

</details>

<details>
<summary><b>Wallet creation failed</b></summary>

- Verifica que las API keys sean correctas
- Revisa la conexión a internet
- Mira la consola para el mensaje de error detallado

</details>

## 🔗 Recursos

- [Documentación Openfort Unity](https://openfort.io/docs/libraries/unity)
- [Firebase Unity Setup](https://firebase.google.com/docs/unity/setup)
- [Serie de Videos CodaLabs](https://youtube.com/@CodaLabs)
- [Discord Openfort](https://discord.gg/openfort)

## 📄 Licencia

Este proyecto está bajo la licencia MIT. Ver [LICENSE](LICENSE) para más detalles.

## 🤝 Contribuir

¡Las contribuciones son bienvenidas! Por favor abre un issue o pull request.

---

<p align="center">
  Made with ❤️ by <a href="https://github.com/CodaLabs-xyz">CodaLabs</a>
</p>
