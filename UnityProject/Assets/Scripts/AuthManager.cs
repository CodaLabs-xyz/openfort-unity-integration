using UnityEngine;
using System;
using System.Threading.Tasks;

// Note: In your actual project, uncomment the Firebase using statement
// using Firebase;
// using Firebase.Auth;
// using Firebase.Extensions;

namespace OpenfortDemo.Managers
{
    /// <summary>
    /// Manages Firebase authentication and integrates with Openfort for wallet creation.
    /// Uses singleton pattern for global access throughout the game.
    /// </summary>
    public class AuthManager : MonoBehaviour
    {
        #region Singleton
        public static AuthManager Instance { get; private set; }
        #endregion

        #region Inspector Fields
        [Header("Debug Settings")]
        [SerializeField]
        private bool enableDebugLogs = true;

        [Header("Auto-Login")]
        [SerializeField]
        [Tooltip("Attempt to restore previous session on start")]
        private bool autoRestoreSession = true;
        #endregion

        #region Private Fields
        // Uncomment when Firebase SDK is installed:
        // private FirebaseAuth _auth;
        // private FirebaseUser _user;

        // Placeholder for demo (remove when using actual SDK)
        private string _userId;
        private string _userEmail;
        private bool _isLoggedIn;
        private bool _isInitialized;
        #endregion

        #region Public Properties
        /// <summary>
        /// Returns true if a user is currently logged in.
        /// </summary>
        public bool IsLoggedIn => _isLoggedIn;
        // With actual SDK: public bool IsLoggedIn => _user != null;

        /// <summary>
        /// Returns the current user's ID, or null if not logged in.
        /// </summary>
        public string UserId => _userId;
        // With actual SDK: public string UserId => _user?.UserId;

        /// <summary>
        /// Returns the current user's email, or null if not logged in.
        /// </summary>
        public string Email => _userEmail;
        // With actual SDK: public string Email => _user?.Email;

        /// <summary>
        /// Returns true if Firebase is initialized and ready.
        /// </summary>
        public bool IsInitialized => _isInitialized;
        #endregion

        #region Events
        /// <summary>
        /// Fired when authentication state changes. Passes true if logged in, false otherwise.
        /// </summary>
        public event Action<bool> OnAuthStateChanged;

        /// <summary>
        /// Fired when authentication fails. Passes a user-friendly error message.
        /// </summary>
        public event Action<string> OnAuthError;

        /// <summary>
        /// Fired when authentication is in progress. Passes true when starting, false when complete.
        /// </summary>
        public event Action<bool> OnAuthLoading;
        #endregion

        #region Unity Lifecycle
        private void Awake()
        {
            // Enforce singleton pattern
            if (Instance != null && Instance != this)
            {
                Log("Duplicate AuthManager detected, destroying...");
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private async void Start()
        {
            await InitializeFirebase();

            if (autoRestoreSession && _isInitialized)
            {
                await TryRestoreSession();
            }
        }

        private void OnDestroy()
        {
            // Actual SDK cleanup:
            // if (_auth != null)
            // {
            //     _auth.StateChanged -= HandleAuthStateChanged;
            // }

            if (Instance == this)
            {
                Instance = null;
            }
        }
        #endregion

        #region Initialization
        /// <summary>
        /// Initializes Firebase Authentication.
        /// </summary>
        private async Task InitializeFirebase()
        {
            Log("Initializing Firebase...");

            try
            {
                // Actual Firebase initialization:
                // var dependencyStatus = await FirebaseApp.CheckAndFixDependenciesAsync();
                //
                // if (dependencyStatus != DependencyStatus.Available)
                // {
                //     LogError($"Could not resolve Firebase dependencies: {dependencyStatus}");
                //     return;
                // }
                //
                // _auth = FirebaseAuth.DefaultInstance;
                // _auth.StateChanged += HandleAuthStateChanged;
                //
                // // Check if already logged in
                // if (_auth.CurrentUser != null)
                // {
                //     _user = _auth.CurrentUser;
                //     OnAuthStateChanged?.Invoke(true);
                // }

                // Demo placeholder
                await Task.Delay(500); // Simulate initialization
                _isInitialized = true;

                Log("Firebase initialized successfully");
            }
            catch (Exception e)
            {
                LogError($"Firebase initialization failed: {e.Message}");
                _isInitialized = false;
            }
        }

        /// <summary>
        /// Handles Firebase auth state changes.
        /// </summary>
        // private void HandleAuthStateChanged(object sender, EventArgs e)
        // {
        //     if (_auth.CurrentUser != _user)
        //     {
        //         bool wasLoggedIn = _user != null;
        //         _user = _auth.CurrentUser;
        //         bool isLoggedIn = _user != null;
        //
        //         if (wasLoggedIn != isLoggedIn)
        //         {
        //             Log($"Auth state changed: {(isLoggedIn ? "Logged in" : "Logged out")}");
        //             OnAuthStateChanged?.Invoke(isLoggedIn);
        //         }
        //     }
        // }
        #endregion

        #region Authentication Methods
        /// <summary>
        /// Signs in a user with email and password, then creates their Openfort wallet.
        /// </summary>
        /// <param name="email">User's email address.</param>
        /// <param name="password">User's password.</param>
        /// <returns>True if sign-in and wallet creation succeeded.</returns>
        public async Task<bool> SignInWithEmail(string email, string password)
        {
            if (!_isInitialized)
            {
                OnAuthError?.Invoke("Authentication service not ready");
                return false;
            }

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                OnAuthError?.Invoke("Email and password are required");
                return false;
            }

            OnAuthLoading?.Invoke(true);
            Log($"Signing in user: {email}");

            try
            {
                // Actual Firebase sign-in:
                // var result = await _auth.SignInWithEmailAndPasswordAsync(email, password);
                // _user = result.User;
                //
                // // Get ID token for Openfort
                // string idToken = await _user.TokenAsync(true);
                //
                // // Create embedded wallet
                // bool walletCreated = await OpenfortManager.Instance.CreateEmbeddedWallet(idToken);

                // Demo placeholder
                await Task.Delay(1000); // Simulate network
                _userId = Guid.NewGuid().ToString();
                _userEmail = email;
                _isLoggedIn = true;

                // Cache for session restore
                PlayerPrefs.SetString("demo_user_email", email);
                PlayerPrefs.Save();

                // Create wallet with mock token
                string mockIdToken = Convert.ToBase64String(Guid.NewGuid().ToByteArray());
                bool walletCreated = await OpenfortManager.Instance.CreateEmbeddedWallet(mockIdToken);

                if (!walletCreated)
                {
                    // Wallet creation failed, but auth succeeded
                    // You might want to handle this differently
                    LogWarning("Wallet creation failed after successful authentication");
                }

                Log("Sign-in successful");
                OnAuthStateChanged?.Invoke(true);
                OnAuthLoading?.Invoke(false);

                return walletCreated;
            }
            catch (Exception e)
            {
                string friendlyError = GetFriendlyErrorMessage(e);
                LogError($"Sign-in failed: {e.Message}");
                OnAuthError?.Invoke(friendlyError);
                OnAuthLoading?.Invoke(false);
                return false;
            }
        }

        /// <summary>
        /// Creates a new account with email and password, then creates their Openfort wallet.
        /// </summary>
        /// <param name="email">User's email address.</param>
        /// <param name="password">User's password (min 6 characters).</param>
        /// <returns>True if account creation and wallet creation succeeded.</returns>
        public async Task<bool> CreateAccount(string email, string password)
        {
            if (!_isInitialized)
            {
                OnAuthError?.Invoke("Authentication service not ready");
                return false;
            }

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                OnAuthError?.Invoke("Email and password are required");
                return false;
            }

            if (password.Length < 6)
            {
                OnAuthError?.Invoke("Password must be at least 6 characters");
                return false;
            }

            OnAuthLoading?.Invoke(true);
            Log($"Creating account for: {email}");

            try
            {
                // Actual Firebase account creation:
                // var result = await _auth.CreateUserWithEmailAndPasswordAsync(email, password);
                // _user = result.User;
                //
                // // Get ID token for Openfort
                // string idToken = await _user.TokenAsync(true);
                //
                // // Create embedded wallet
                // bool walletCreated = await OpenfortManager.Instance.CreateEmbeddedWallet(idToken);

                // Demo placeholder
                await Task.Delay(1000); // Simulate network
                _userId = Guid.NewGuid().ToString();
                _userEmail = email;
                _isLoggedIn = true;

                // Cache for session restore
                PlayerPrefs.SetString("demo_user_email", email);
                PlayerPrefs.Save();

                // Create wallet with mock token
                string mockIdToken = Convert.ToBase64String(Guid.NewGuid().ToByteArray());
                bool walletCreated = await OpenfortManager.Instance.CreateEmbeddedWallet(mockIdToken);

                if (!walletCreated)
                {
                    LogWarning("Wallet creation failed after successful account creation");
                }

                Log("Account creation successful");
                OnAuthStateChanged?.Invoke(true);
                OnAuthLoading?.Invoke(false);

                return walletCreated;
            }
            catch (Exception e)
            {
                string friendlyError = GetFriendlyErrorMessage(e);
                LogError($"Account creation failed: {e.Message}");
                OnAuthError?.Invoke(friendlyError);
                OnAuthLoading?.Invoke(false);
                return false;
            }
        }

        /// <summary>
        /// Signs out the current user and clears their wallet.
        /// </summary>
        public void SignOut()
        {
            Log("Signing out...");

            // Actual Firebase sign-out:
            // _auth.SignOut();
            // _user = null;

            // Demo placeholder
            _userId = null;
            _userEmail = null;
            _isLoggedIn = false;

            // Clear cached data
            PlayerPrefs.DeleteKey("demo_user_email");
            PlayerPrefs.Save();

            // Clear wallet
            OpenfortManager.Instance?.ClearWalletCache();

            OnAuthStateChanged?.Invoke(false);
            Log("Sign-out complete");
        }

        /// <summary>
        /// Attempts to restore a previous session on app start.
        /// </summary>
        private async Task TryRestoreSession()
        {
            Log("Attempting to restore session...");

            // Actual Firebase session restore happens automatically
            // Just need to recover the wallet:
            // if (_auth.CurrentUser != null)
            // {
            //     await OpenfortManager.Instance.TryRecoverSession();
            // }

            // Demo: Check for cached user
            string cachedEmail = PlayerPrefs.GetString("demo_user_email", null);
            if (!string.IsNullOrEmpty(cachedEmail))
            {
                _userEmail = cachedEmail;
                _userId = Guid.NewGuid().ToString();
                _isLoggedIn = true;

                bool recovered = await OpenfortManager.Instance.TryRecoverSession();
                if (recovered)
                {
                    Log("Session restored successfully");
                    OnAuthStateChanged?.Invoke(true);
                }
                else
                {
                    // Auth restored but wallet didn't - need fresh login
                    Log("Session partial restore - wallet needs recreation");
                    _isLoggedIn = false;
                    _userId = null;
                    _userEmail = null;
                }
            }
        }

        /// <summary>
        /// Sends a password reset email to the specified address.
        /// </summary>
        /// <param name="email">The email address to send reset instructions to.</param>
        /// <returns>True if the email was sent successfully.</returns>
        public async Task<bool> SendPasswordResetEmail(string email)
        {
            if (!_isInitialized)
            {
                OnAuthError?.Invoke("Authentication service not ready");
                return false;
            }

            try
            {
                Log($"Sending password reset email to: {email}");

                // Actual Firebase:
                // await _auth.SendPasswordResetEmailAsync(email);

                // Demo placeholder
                await Task.Delay(500);

                Log("Password reset email sent");
                return true;
            }
            catch (Exception e)
            {
                LogError($"Password reset failed: {e.Message}");
                OnAuthError?.Invoke("Failed to send password reset email");
                return false;
            }
        }
        #endregion

        #region Error Handling
        /// <summary>
        /// Converts Firebase exceptions to user-friendly messages.
        /// </summary>
        private string GetFriendlyErrorMessage(Exception e)
        {
            // With actual Firebase SDK:
            // if (e is FirebaseException firebaseEx)
            // {
            //     return firebaseEx.ErrorCode switch
            //     {
            //         AuthError.InvalidEmail => "Invalid email address",
            //         AuthError.WeakPassword => "Password is too weak (min 6 characters)",
            //         AuthError.EmailAlreadyInUse => "Email is already registered",
            //         AuthError.WrongPassword => "Incorrect password",
            //         AuthError.UserNotFound => "No account found with this email",
            //         AuthError.TooManyRequests => "Too many attempts. Please try again later",
            //         AuthError.NetworkRequestFailed => "Network error. Check your connection",
            //         _ => "Authentication failed. Please try again"
            //     };
            // }

            // Demo placeholder - parse common error patterns
            string message = e.Message.ToLower();

            if (message.Contains("invalid") && message.Contains("email"))
                return "Invalid email address";
            if (message.Contains("weak") || message.Contains("password"))
                return "Password is too weak (min 6 characters)";
            if (message.Contains("already") || message.Contains("exists"))
                return "Email is already registered";
            if (message.Contains("wrong") || message.Contains("incorrect"))
                return "Incorrect password";
            if (message.Contains("not found") || message.Contains("no user"))
                return "No account found with this email";
            if (message.Contains("network") || message.Contains("connection"))
                return "Network error. Check your connection";

            return "Authentication failed. Please try again";
        }
        #endregion

        #region Logging
        private void Log(string message)
        {
            if (enableDebugLogs)
            {
                Debug.Log($"[AuthManager] {message}");
            }
        }

        private void LogWarning(string message)
        {
            Debug.LogWarning($"[AuthManager] {message}");
        }

        private void LogError(string message)
        {
            Debug.LogError($"[AuthManager] {message}");
        }
        #endregion
    }
}
