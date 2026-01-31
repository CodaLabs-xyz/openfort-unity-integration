using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using OpenfortDemo.Managers;

namespace OpenfortDemo
{
    /// <summary>
    /// Central game state manager that coordinates authentication, wallet state, and game flow.
    /// Provides a single point of access for checking if the player is ready to play.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        #region Singleton
        public static GameManager Instance { get; private set; }
        #endregion

        #region Inspector Fields
        [Header("Scene References")]
        [SerializeField]
        [Tooltip("Name of the login/auth scene")]
        private string loginSceneName = "LoginScene";

        [SerializeField]
        [Tooltip("Name of the main menu scene")]
        private string mainMenuSceneName = "MainMenuScene";

        [SerializeField]
        [Tooltip("Name of the gameplay scene")]
        private string gameplaySceneName = "GameplayScene";

        [Header("UI Panels (if using single scene)")]
        [SerializeField]
        private GameObject loginPanel;

        [SerializeField]
        private GameObject mainMenuPanel;

        [SerializeField]
        private GameObject gameplayPanel;

        [Header("Settings")]
        [SerializeField]
        private bool useMultipleScenes = false;

        [SerializeField]
        private bool enableDebugLogs = true;
        #endregion

        #region Game State
        public enum GameState
        {
            Initializing,
            Login,
            MainMenu,
            Playing,
            Paused
        }

        private GameState _currentState = GameState.Initializing;
        public GameState CurrentState => _currentState;
        #endregion

        #region Public Properties
        /// <summary>
        /// Returns true if the player is authenticated and has a wallet ready.
        /// This is the main check for "can this player do blockchain things?"
        /// </summary>
        public bool IsPlayerReady
        {
            get
            {
                bool isAuthenticated = AuthManager.Instance?.IsLoggedIn ?? false;
                bool hasWallet = OpenfortManager.Instance?.IsWalletReady ?? false;
                return isAuthenticated && hasWallet;
            }
        }

        /// <summary>
        /// Returns the player's wallet address if ready, null otherwise.
        /// </summary>
        public string PlayerWalletAddress => OpenfortManager.Instance?.WalletAddress;

        /// <summary>
        /// Returns the player's email if logged in, null otherwise.
        /// </summary>
        public string PlayerEmail => AuthManager.Instance?.Email;
        #endregion

        #region Events
        /// <summary>
        /// Fired when the game state changes. Passes the new state.
        /// </summary>
        public event Action<GameState> OnStateChanged;

        /// <summary>
        /// Fired when the player becomes ready (authenticated + wallet).
        /// </summary>
        public event Action OnPlayerReady;

        /// <summary>
        /// Fired when the player is no longer ready (logout or wallet issue).
        /// </summary>
        public event Action OnPlayerNotReady;
        #endregion

        #region Unity Lifecycle
        private void Awake()
        {
            // Enforce singleton
            if (Instance != null && Instance != this)
            {
                Log("Duplicate GameManager detected, destroying...");
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            SubscribeToEvents();
            InitializeGameState();
        }

        private void OnDestroy()
        {
            UnsubscribeFromEvents();

            if (Instance == this)
            {
                Instance = null;
            }
        }
        #endregion

        #region Event Subscription
        private void SubscribeToEvents()
        {
            if (AuthManager.Instance != null)
            {
                AuthManager.Instance.OnAuthStateChanged += HandleAuthStateChanged;
            }

            if (OpenfortManager.Instance != null)
            {
                OpenfortManager.Instance.OnWalletCreated += HandleWalletCreated;
                OpenfortManager.Instance.OnWalletCleared += HandleWalletCleared;
            }
        }

        private void UnsubscribeFromEvents()
        {
            if (AuthManager.Instance != null)
            {
                AuthManager.Instance.OnAuthStateChanged -= HandleAuthStateChanged;
            }

            if (OpenfortManager.Instance != null)
            {
                OpenfortManager.Instance.OnWalletCreated -= HandleWalletCreated;
                OpenfortManager.Instance.OnWalletCleared -= HandleWalletCleared;
            }
        }
        #endregion

        #region Event Handlers
        private void HandleAuthStateChanged(bool isLoggedIn)
        {
            Log($"Auth state changed: {(isLoggedIn ? "Logged in" : "Logged out")}");

            if (!isLoggedIn)
            {
                // User logged out
                OnPlayerNotReady?.Invoke();
                TransitionToState(GameState.Login);
            }
        }

        private void HandleWalletCreated(string address)
        {
            Log($"Wallet created: {address}");

            if (IsPlayerReady)
            {
                OnPlayerReady?.Invoke();
                TransitionToState(GameState.MainMenu);
            }
        }

        private void HandleWalletCleared()
        {
            Log("Wallet cleared");
            OnPlayerNotReady?.Invoke();
        }
        #endregion

        #region State Management
        private void InitializeGameState()
        {
            Log("Initializing game state...");

            // Check if player is already ready (restored session)
            if (IsPlayerReady)
            {
                Log("Player session restored, going to main menu");
                TransitionToState(GameState.MainMenu);
            }
            else
            {
                Log("No active session, showing login");
                TransitionToState(GameState.Login);
            }
        }

        /// <summary>
        /// Transitions to a new game state.
        /// </summary>
        public void TransitionToState(GameState newState)
        {
            if (_currentState == newState)
            {
                return;
            }

            Log($"State transition: {_currentState} -> {newState}");
            _currentState = newState;

            // Update UI/scenes based on state
            if (useMultipleScenes)
            {
                LoadSceneForState(newState);
            }
            else
            {
                UpdatePanelsForState(newState);
            }

            OnStateChanged?.Invoke(newState);
        }

        private void LoadSceneForState(GameState state)
        {
            string sceneName = state switch
            {
                GameState.Login => loginSceneName,
                GameState.MainMenu => mainMenuSceneName,
                GameState.Playing => gameplaySceneName,
                _ => null
            };

            if (!string.IsNullOrEmpty(sceneName))
            {
                SceneManager.LoadScene(sceneName);
            }
        }

        private void UpdatePanelsForState(GameState state)
        {
            // Hide all panels first
            if (loginPanel != null) loginPanel.SetActive(false);
            if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
            if (gameplayPanel != null) gameplayPanel.SetActive(false);

            // Show appropriate panel
            switch (state)
            {
                case GameState.Login:
                    if (loginPanel != null) loginPanel.SetActive(true);
                    break;

                case GameState.MainMenu:
                    if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
                    break;

                case GameState.Playing:
                case GameState.Paused:
                    if (gameplayPanel != null) gameplayPanel.SetActive(true);
                    break;
            }
        }
        #endregion

        #region Public Actions
        /// <summary>
        /// Call this when the player clicks "Play" on the main menu.
        /// Verifies the player is ready before starting gameplay.
        /// </summary>
        public bool StartGame()
        {
            if (!IsPlayerReady)
            {
                Log("Cannot start game: player not ready");
                return false;
            }

            Log("Starting game...");
            TransitionToState(GameState.Playing);
            return true;
        }

        /// <summary>
        /// Returns to the main menu from gameplay.
        /// </summary>
        public void ReturnToMainMenu()
        {
            if (IsPlayerReady)
            {
                TransitionToState(GameState.MainMenu);
            }
            else
            {
                TransitionToState(GameState.Login);
            }
        }

        /// <summary>
        /// Logs the player out and returns to login screen.
        /// </summary>
        public void Logout()
        {
            Log("Logging out...");
            AuthManager.Instance?.SignOut();
            // State transition handled by HandleAuthStateChanged
        }

        /// <summary>
        /// Pauses/unpauses the game.
        /// </summary>
        public void TogglePause()
        {
            if (_currentState == GameState.Playing)
            {
                TransitionToState(GameState.Paused);
                Time.timeScale = 0f;
            }
            else if (_currentState == GameState.Paused)
            {
                TransitionToState(GameState.Playing);
                Time.timeScale = 1f;
            }
        }
        #endregion

        #region Blockchain Actions
        /// <summary>
        /// Example method showing how to gate blockchain actions behind IsPlayerReady.
        /// </summary>
        public async void PerformBlockchainAction()
        {
            if (!IsPlayerReady)
            {
                Log("Cannot perform blockchain action: player not ready");
                return;
            }

            // Example: Sign a message
            string message = "Verify ownership for game action";
            string signature = await OpenfortManager.Instance.SignMessage(message);

            if (signature != null)
            {
                Log($"Action signed: {signature.Substring(0, 20)}...");
                // Send signature to your game server for verification
            }
        }
        #endregion

        #region Development Helpers
        /// <summary>
        /// Resets all state for development/testing.
        /// </summary>
        [ContextMenu("Reset All State")]
        public void ResetAllState()
        {
            Log("Resetting all state...");

            AuthManager.Instance?.SignOut();
            OpenfortManager.Instance?.ClearWalletCache();

            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();

            TransitionToState(GameState.Login);

            Log("Reset complete");
        }

        /// <summary>
        /// Logs current state for debugging.
        /// </summary>
        [ContextMenu("Log Current State")]
        public void LogCurrentState()
        {
            Debug.Log($"=== GameManager State ===");
            Debug.Log($"Current State: {_currentState}");
            Debug.Log($"Is Player Ready: {IsPlayerReady}");
            Debug.Log($"Is Logged In: {AuthManager.Instance?.IsLoggedIn}");
            Debug.Log($"Has Wallet: {OpenfortManager.Instance?.IsWalletReady}");
            Debug.Log($"Wallet Address: {PlayerWalletAddress ?? "None"}");
            Debug.Log($"Player Email: {PlayerEmail ?? "None"}");
            Debug.Log($"========================");
        }
        #endregion

        #region Logging
        private void Log(string message)
        {
            if (enableDebugLogs)
            {
                Debug.Log($"[GameManager] {message}");
            }
        }
        #endregion
    }
}
