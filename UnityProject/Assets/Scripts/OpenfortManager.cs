using UnityEngine;
using System;
using System.Threading.Tasks;

// Note: In your actual project, uncomment the Openfort using statement
// using Openfort;

namespace OpenfortDemo.Managers
{
    /// <summary>
    /// Manages the Openfort SDK integration for embedded wallet functionality.
    /// Uses singleton pattern for global access throughout the game.
    /// </summary>
    public class OpenfortManager : MonoBehaviour
    {
        #region Singleton
        public static OpenfortManager Instance { get; private set; }
        #endregion

        #region Inspector Fields
        [Header("Openfort Configuration")]
        [SerializeField]
        [Tooltip("Your Openfort publishable key (starts with pk_)")]
        private string publishableKey = "";

        [Header("Debug Settings")]
        [SerializeField]
        private bool enableDebugLogs = true;
        #endregion

        #region Private Fields
        // Uncomment when Openfort SDK is installed:
        // private OpenfortClient _client;
        // private EmbeddedSigner _signer;

        // Placeholder for demo (remove when using actual SDK)
        private string _walletAddress;
        private bool _isWalletReady;
        #endregion

        #region Public Properties
        /// <summary>
        /// Returns true if the embedded wallet is ready for use.
        /// </summary>
        public bool IsWalletReady => _isWalletReady;
        // With actual SDK: public bool IsWalletReady => _signer?.IsReady ?? false;

        /// <summary>
        /// Returns the wallet address if ready, null otherwise.
        /// </summary>
        public string WalletAddress => _walletAddress;
        // With actual SDK: public string WalletAddress => _signer?.Address;

        /// <summary>
        /// Returns true if the Openfort client is initialized.
        /// </summary>
        public bool IsInitialized { get; private set; }
        #endregion

        #region Events
        /// <summary>
        /// Fired when a wallet is successfully created. Passes the wallet address.
        /// </summary>
        public event Action<string> OnWalletCreated;

        /// <summary>
        /// Fired when wallet creation fails. Passes the error message.
        /// </summary>
        public event Action<string> OnWalletError;

        /// <summary>
        /// Fired when the wallet is cleared/logged out.
        /// </summary>
        public event Action OnWalletCleared;
        #endregion

        #region Unity Lifecycle
        private void Awake()
        {
            // Enforce singleton pattern
            if (Instance != null && Instance != this)
            {
                Log("Duplicate OpenfortManager detected, destroying...");
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            InitializeClient();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }
        #endregion

        #region Initialization
        /// <summary>
        /// Initializes the Openfort client with the configured publishable key.
        /// </summary>
        private void InitializeClient()
        {
            if (string.IsNullOrEmpty(publishableKey))
            {
                LogError("Publishable key is not set! Please configure in Inspector.");
                return;
            }

            if (!publishableKey.StartsWith("pk_"))
            {
                LogWarning("Publishable key should start with 'pk_'. Please verify your key.");
            }

            try
            {
                // Actual SDK initialization:
                // _client = new OpenfortClient(publishableKey);

                IsInitialized = true;
                Log("Openfort client initialized successfully");
            }
            catch (Exception e)
            {
                LogError($"Failed to initialize Openfort client: {e.Message}");
                IsInitialized = false;
            }
        }
        #endregion

        #region Wallet Operations
        /// <summary>
        /// Creates an embedded wallet for the authenticated user.
        /// </summary>
        /// <param name="idToken">The ID token from your authentication provider (Firebase, Auth0, etc.)</param>
        /// <returns>True if wallet creation succeeded, false otherwise.</returns>
        public async Task<bool> CreateEmbeddedWallet(string idToken)
        {
            if (!IsInitialized)
            {
                LogError("Cannot create wallet: Openfort client not initialized");
                OnWalletError?.Invoke("Client not initialized");
                return false;
            }

            if (string.IsNullOrEmpty(idToken))
            {
                LogError("Cannot create wallet: ID token is null or empty");
                OnWalletError?.Invoke("Invalid ID token");
                return false;
            }

            try
            {
                Log("Creating embedded wallet...");

                // Actual SDK call:
                // _signer = await _client.CreateEmbeddedSigner(idToken);
                // _walletAddress = _signer.Address;
                // _isWalletReady = _signer.IsReady;

                // Demo placeholder - generates a mock address
                await Task.Delay(1500); // Simulate network delay
                _walletAddress = GenerateMockAddress();
                _isWalletReady = true;

                Log($"Wallet created successfully: {_walletAddress}");
                OnWalletCreated?.Invoke(_walletAddress);

                return true;
            }
            catch (Exception e)
            {
                LogError($"Wallet creation failed: {e.Message}");
                OnWalletError?.Invoke(e.Message);
                return false;
            }
        }

        /// <summary>
        /// Attempts to recover an existing wallet session.
        /// Call this on app start to check for existing sessions.
        /// </summary>
        /// <returns>True if a session was recovered, false otherwise.</returns>
        public async Task<bool> TryRecoverSession()
        {
            if (!IsInitialized)
            {
                return false;
            }

            try
            {
                Log("Attempting to recover wallet session...");

                // Actual SDK call:
                // var recovered = await _client.TryRecoverSigner();
                // if (recovered != null)
                // {
                //     _signer = recovered;
                //     _walletAddress = _signer.Address;
                //     _isWalletReady = true;
                //     OnWalletCreated?.Invoke(_walletAddress);
                //     return true;
                // }

                // Check for cached session (demo)
                string cachedAddress = PlayerPrefs.GetString("openfort_wallet_address", null);
                if (!string.IsNullOrEmpty(cachedAddress))
                {
                    _walletAddress = cachedAddress;
                    _isWalletReady = true;
                    Log($"Recovered wallet session: {_walletAddress}");
                    OnWalletCreated?.Invoke(_walletAddress);
                    return true;
                }

                Log("No existing session found");
                return false;
            }
            catch (Exception e)
            {
                LogError($"Session recovery failed: {e.Message}");
                return false;
            }
        }

        /// <summary>
        /// Signs a message with the embedded wallet.
        /// </summary>
        /// <param name="message">The message to sign.</param>
        /// <returns>The signature, or null if signing failed.</returns>
        public async Task<string> SignMessage(string message)
        {
            if (!IsWalletReady)
            {
                LogError("Cannot sign: Wallet not ready");
                return null;
            }

            try
            {
                Log($"Signing message: {message.Substring(0, Math.Min(50, message.Length))}...");

                // Actual SDK call:
                // string signature = await _signer.SignMessage(message);
                // return signature;

                // Demo placeholder
                await Task.Delay(500);
                return "0x" + Guid.NewGuid().ToString("N");
            }
            catch (Exception e)
            {
                LogError($"Message signing failed: {e.Message}");
                return null;
            }
        }

        /// <summary>
        /// Clears the current wallet session and cache.
        /// Call this when the user logs out.
        /// </summary>
        public void ClearWalletCache()
        {
            Log("Clearing wallet cache...");

            // Actual SDK cleanup:
            // _signer?.Dispose();
            // _signer = null;

            _walletAddress = null;
            _isWalletReady = false;

            // Clear persisted data
            PlayerPrefs.DeleteKey("openfort_session");
            PlayerPrefs.DeleteKey("openfort_wallet_address");
            PlayerPrefs.Save();

            OnWalletCleared?.Invoke();
            Log("Wallet cache cleared");
        }
        #endregion

        #region Helper Methods
        /// <summary>
        /// Generates a mock Ethereum address for demo purposes.
        /// Remove this when using actual SDK.
        /// </summary>
        private string GenerateMockAddress()
        {
            var random = new System.Random();
            var bytes = new byte[20];
            random.NextBytes(bytes);
            string address = "0x" + BitConverter.ToString(bytes).Replace("-", "").ToLower();

            // Cache for session recovery demo
            PlayerPrefs.SetString("openfort_wallet_address", address);
            PlayerPrefs.Save();

            return address;
        }

        /// <summary>
        /// Returns a truncated version of the wallet address for display.
        /// </summary>
        /// <param name="fullAddress">The full wallet address.</param>
        /// <returns>Truncated address like "0x1234...5678"</returns>
        public static string TruncateAddress(string fullAddress)
        {
            if (string.IsNullOrEmpty(fullAddress) || fullAddress.Length < 10)
            {
                return fullAddress;
            }

            return $"{fullAddress.Substring(0, 6)}...{fullAddress.Substring(fullAddress.Length - 4)}";
        }
        #endregion

        #region Logging
        private void Log(string message)
        {
            if (enableDebugLogs)
            {
                Debug.Log($"[OpenfortManager] {message}");
            }
        }

        private void LogWarning(string message)
        {
            Debug.LogWarning($"[OpenfortManager] {message}");
        }

        private void LogError(string message)
        {
            Debug.LogError($"[OpenfortManager] {message}");
        }
        #endregion

        #region Editor Validation
#if UNITY_EDITOR
        private void OnValidate()
        {
            if (!string.IsNullOrEmpty(publishableKey) && !publishableKey.StartsWith("pk_"))
            {
                Debug.LogWarning("[OpenfortManager] Publishable key should start with 'pk_'");
            }
        }
#endif
        #endregion
    }
}
