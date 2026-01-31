using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using OpenfortDemo.Managers;

namespace OpenfortDemo.UI
{
    /// <summary>
    /// UI controller for the login form.
    /// Handles user input for email/password authentication.
    /// </summary>
    public class LoginController : MonoBehaviour
    {
        #region Inspector Fields
        [Header("Input Fields")]
        [SerializeField]
        [Tooltip("Input field for email address")]
        private InputField emailInput;

        [SerializeField]
        [Tooltip("Input field for password")]
        private InputField passwordInput;

        [Header("Buttons")]
        [SerializeField]
        [Tooltip("Button to trigger login")]
        private Button loginButton;

        [SerializeField]
        [Tooltip("Button to create new account")]
        private Button createAccountButton;

        [SerializeField]
        [Tooltip("Button to request password reset (optional)")]
        private Button forgotPasswordButton;

        [Header("Feedback")]
        [SerializeField]
        [Tooltip("Text to display error messages")]
        private Text errorText;

        [SerializeField]
        [Tooltip("Loading indicator shown during auth")]
        private GameObject loadingIndicator;

        [Header("Settings")]
        [SerializeField]
        [Tooltip("Minimum password length")]
        private int minPasswordLength = 6;

        [SerializeField]
        [Tooltip("Clear password field after failed attempt")]
        private bool clearPasswordOnError = true;

        [SerializeField]
        [Tooltip("Duration to show error messages")]
        private float errorDisplayDuration = 5f;
        #endregion

        #region Private Fields
        private Coroutine _errorCoroutine;
        #endregion

        #region Unity Lifecycle
        private void Start()
        {
            // Setup button listeners
            if (loginButton != null)
            {
                loginButton.onClick.AddListener(OnLoginClicked);
            }

            if (createAccountButton != null)
            {
                createAccountButton.onClick.AddListener(OnCreateAccountClicked);
            }

            if (forgotPasswordButton != null)
            {
                forgotPasswordButton.onClick.AddListener(OnForgotPasswordClicked);
            }

            // Subscribe to auth events
            if (AuthManager.Instance != null)
            {
                AuthManager.Instance.OnAuthError += ShowError;
                AuthManager.Instance.OnAuthLoading += SetLoadingState;
            }

            // Initialize UI state
            ClearError();
            SetLoadingState(false);
        }

        private void OnDestroy()
        {
            // Unsubscribe from events
            if (AuthManager.Instance != null)
            {
                AuthManager.Instance.OnAuthError -= ShowError;
                AuthManager.Instance.OnAuthLoading -= SetLoadingState;
            }
        }

        private void Update()
        {
            // Allow Enter key to submit form
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                if (loginButton != null && loginButton.interactable)
                {
                    OnLoginClicked();
                }
            }
        }
        #endregion

        #region Button Handlers
        private async void OnLoginClicked()
        {
            ClearError();

            // Validate input
            if (!ValidateInput(out string email, out string password))
            {
                return;
            }

            Debug.Log($"[LoginController] Attempting login for: {email}");

            bool success = await AuthManager.Instance.SignInWithEmail(email, password);

            if (!success && clearPasswordOnError)
            {
                ClearPasswordField();
            }
        }

        private async void OnCreateAccountClicked()
        {
            ClearError();

            // Validate input
            if (!ValidateInput(out string email, out string password))
            {
                return;
            }

            // Additional validation for account creation
            if (password.Length < minPasswordLength)
            {
                ShowError($"Password must be at least {minPasswordLength} characters");
                return;
            }

            Debug.Log($"[LoginController] Creating account for: {email}");

            bool success = await AuthManager.Instance.CreateAccount(email, password);

            if (!success && clearPasswordOnError)
            {
                ClearPasswordField();
            }
        }

        private async void OnForgotPasswordClicked()
        {
            ClearError();

            string email = emailInput?.text?.Trim() ?? "";

            if (string.IsNullOrEmpty(email))
            {
                ShowError("Please enter your email address first");
                return;
            }

            if (!IsValidEmail(email))
            {
                ShowError("Please enter a valid email address");
                return;
            }

            bool success = await AuthManager.Instance.SendPasswordResetEmail(email);

            if (success)
            {
                ShowMessage("Password reset email sent! Check your inbox.", false);
            }
        }
        #endregion

        #region Validation
        private bool ValidateInput(out string email, out string password)
        {
            email = emailInput?.text?.Trim() ?? "";
            password = passwordInput?.text ?? "";

            if (string.IsNullOrEmpty(email))
            {
                ShowError("Please enter your email address");
                return false;
            }

            if (!IsValidEmail(email))
            {
                ShowError("Please enter a valid email address");
                return false;
            }

            if (string.IsNullOrEmpty(password))
            {
                ShowError("Please enter your password");
                return false;
            }

            return true;
        }

        private bool IsValidEmail(string email)
        {
            // Simple email validation
            if (string.IsNullOrEmpty(email))
                return false;

            int atIndex = email.IndexOf('@');
            if (atIndex <= 0)
                return false;

            int dotIndex = email.LastIndexOf('.');
            if (dotIndex <= atIndex + 1)
                return false;

            if (dotIndex >= email.Length - 1)
                return false;

            return true;
        }
        #endregion

        #region UI Feedback
        private void ShowError(string message)
        {
            ShowMessage(message, true);
        }

        private void ShowMessage(string message, bool isError)
        {
            if (errorText == null)
            {
                Debug.Log($"[LoginController] {(isError ? "Error" : "Info")}: {message}");
                return;
            }

            // Stop any existing error display coroutine
            if (_errorCoroutine != null)
            {
                StopCoroutine(_errorCoroutine);
            }

            errorText.text = message;
            errorText.color = isError ? Color.red : Color.green;
            errorText.gameObject.SetActive(true);

            // Auto-hide after duration
            if (errorDisplayDuration > 0)
            {
                _errorCoroutine = StartCoroutine(HideErrorAfterDelay());
            }
        }

        private void ClearError()
        {
            if (_errorCoroutine != null)
            {
                StopCoroutine(_errorCoroutine);
                _errorCoroutine = null;
            }

            if (errorText != null)
            {
                errorText.text = "";
                errorText.gameObject.SetActive(false);
            }
        }

        private IEnumerator HideErrorAfterDelay()
        {
            yield return new WaitForSeconds(errorDisplayDuration);
            ClearError();
        }

        private void SetLoadingState(bool isLoading)
        {
            // Show/hide loading indicator
            if (loadingIndicator != null)
            {
                loadingIndicator.SetActive(isLoading);
            }

            // Disable buttons while loading
            if (loginButton != null)
            {
                loginButton.interactable = !isLoading;
            }

            if (createAccountButton != null)
            {
                createAccountButton.interactable = !isLoading;
            }

            if (forgotPasswordButton != null)
            {
                forgotPasswordButton.interactable = !isLoading;
            }

            // Disable input fields while loading
            if (emailInput != null)
            {
                emailInput.interactable = !isLoading;
            }

            if (passwordInput != null)
            {
                passwordInput.interactable = !isLoading;
            }
        }

        private void ClearPasswordField()
        {
            if (passwordInput != null)
            {
                passwordInput.text = "";
            }
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Clears all input fields.
        /// Call this when showing the login panel.
        /// </summary>
        public void ClearAllFields()
        {
            if (emailInput != null)
            {
                emailInput.text = "";
            }

            if (passwordInput != null)
            {
                passwordInput.text = "";
            }

            ClearError();
        }

        /// <summary>
        /// Pre-fills the email field.
        /// Useful for "remember me" functionality.
        /// </summary>
        public void SetEmail(string email)
        {
            if (emailInput != null)
            {
                emailInput.text = email;
            }
        }

        /// <summary>
        /// Focuses the email input field.
        /// </summary>
        public void FocusEmailField()
        {
            if (emailInput != null)
            {
                emailInput.Select();
                emailInput.ActivateInputField();
            }
        }
        #endregion
    }
}
