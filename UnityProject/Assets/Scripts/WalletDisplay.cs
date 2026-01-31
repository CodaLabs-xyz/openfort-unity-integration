using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using OpenfortDemo.Managers;

// Note: If using TextMeshPro (recommended), uncomment:
// using TMPro;

namespace OpenfortDemo.UI
{
    /// <summary>
    /// UI component for displaying wallet information.
    /// Shows wallet address, status, and provides copy functionality.
    /// </summary>
    public class WalletDisplay : MonoBehaviour
    {
        #region Inspector Fields
        [Header("UI References")]
        [SerializeField]
        [Tooltip("Text element to display the wallet address")]
        private Text addressText;
        // With TextMeshPro: private TMP_Text addressText;

        [SerializeField]
        [Tooltip("Text element to display wallet status")]
        private Text statusText;
        // With TextMeshPro: private TMP_Text statusText;

        [SerializeField]
        [Tooltip("Button to copy address to clipboard")]
        private Button copyButton;

        [SerializeField]
        [Tooltip("Parent panel to show/hide based on wallet state")]
        private GameObject walletPanel;

        [SerializeField]
        [Tooltip("Loading indicator shown during wallet creation")]
        private GameObject loadingIndicator;

        [Header("Status Colors")]
        [SerializeField]
        private Color readyColor = new Color(0.2f, 0.8f, 0.2f); // Green

        [SerializeField]
        private Color pendingColor = new Color(0.9f, 0.7f, 0.1f); // Yellow

        [SerializeField]
        private Color errorColor = new Color(0.9f, 0.2f, 0.2f); // Red

        [SerializeField]
        private Color disconnectedColor = new Color(0.5f, 0.5f, 0.5f); // Gray

        [Header("Settings")]
        [SerializeField]
        [Tooltip("Duration to show 'Copied!' feedback")]
        private float copiedFeedbackDuration = 1.5f;

        [SerializeField]
        [Tooltip("Show full address on hover/long press")]
        private bool showFullAddressOnHover = true;
        #endregion

        #region Private Fields
        private bool _isCopyFeedbackActive;
        private string _originalStatusText;
        #endregion

        #region Unity Lifecycle
        private void Start()
        {
            // Setup button listener
            if (copyButton != null)
            {
                copyButton.onClick.AddListener(CopyAddressToClipboard);
            }

            // Subscribe to wallet events
            if (OpenfortManager.Instance != null)
            {
                OpenfortManager.Instance.OnWalletCreated += HandleWalletCreated;
                OpenfortManager.Instance.OnWalletError += HandleWalletError;
                OpenfortManager.Instance.OnWalletCleared += HandleWalletCleared;
            }

            // Subscribe to auth events
            if (AuthManager.Instance != null)
            {
                AuthManager.Instance.OnAuthStateChanged += HandleAuthStateChanged;
                AuthManager.Instance.OnAuthLoading += HandleAuthLoading;
            }

            // Initial display update
            UpdateDisplay();
        }

        private void OnDestroy()
        {
            // Unsubscribe from events to prevent memory leaks
            if (OpenfortManager.Instance != null)
            {
                OpenfortManager.Instance.OnWalletCreated -= HandleWalletCreated;
                OpenfortManager.Instance.OnWalletError -= HandleWalletError;
                OpenfortManager.Instance.OnWalletCleared -= HandleWalletCleared;
            }

            if (AuthManager.Instance != null)
            {
                AuthManager.Instance.OnAuthStateChanged -= HandleAuthStateChanged;
                AuthManager.Instance.OnAuthLoading -= HandleAuthLoading;
            }
        }
        #endregion

        #region Event Handlers
        private void HandleWalletCreated(string address)
        {
            HideLoading();
            UpdateDisplay();
        }

        private void HandleWalletError(string error)
        {
            HideLoading();
            ShowError(error);
        }

        private void HandleWalletCleared()
        {
            UpdateDisplay();
        }

        private void HandleAuthStateChanged(bool isLoggedIn)
        {
            if (!isLoggedIn)
            {
                UpdateDisplay();
            }
        }

        private void HandleAuthLoading(bool isLoading)
        {
            if (isLoading)
            {
                ShowLoading("Authenticating...");
            }
        }
        #endregion

        #region Display Methods
        /// <summary>
        /// Updates the display based on current wallet state.
        /// </summary>
        public void UpdateDisplay()
        {
            // Check if managers are available
            if (OpenfortManager.Instance == null)
            {
                SetDisconnectedState();
                return;
            }

            // Check wallet state
            if (OpenfortManager.Instance.IsWalletReady)
            {
                SetWalletReadyState();
            }
            else if (AuthManager.Instance != null && AuthManager.Instance.IsLoggedIn)
            {
                SetWalletPendingState();
            }
            else
            {
                SetDisconnectedState();
            }
        }

        private void SetWalletReadyState()
        {
            if (walletPanel != null)
            {
                walletPanel.SetActive(true);
            }

            if (loadingIndicator != null)
            {
                loadingIndicator.SetActive(false);
            }

            // Display truncated address
            string address = OpenfortManager.Instance.WalletAddress;
            if (addressText != null)
            {
                addressText.text = OpenfortManager.TruncateAddress(address);
            }

            // Update status
            if (statusText != null && !_isCopyFeedbackActive)
            {
                statusText.text = "Wallet Ready";
                statusText.color = readyColor;
            }

            // Enable copy button
            if (copyButton != null)
            {
                copyButton.interactable = true;
            }
        }

        private void SetWalletPendingState()
        {
            if (walletPanel != null)
            {
                walletPanel.SetActive(true);
            }

            if (addressText != null)
            {
                addressText.text = "Creating...";
            }

            if (statusText != null)
            {
                statusText.text = "Setting up wallet";
                statusText.color = pendingColor;
            }

            if (copyButton != null)
            {
                copyButton.interactable = false;
            }

            if (loadingIndicator != null)
            {
                loadingIndicator.SetActive(true);
            }
        }

        private void SetDisconnectedState()
        {
            if (walletPanel != null)
            {
                walletPanel.SetActive(false);
            }

            if (addressText != null)
            {
                addressText.text = "No Wallet";
            }

            if (statusText != null)
            {
                statusText.text = "Not Connected";
                statusText.color = disconnectedColor;
            }

            if (copyButton != null)
            {
                copyButton.interactable = false;
            }

            if (loadingIndicator != null)
            {
                loadingIndicator.SetActive(false);
            }
        }

        /// <summary>
        /// Shows the loading state with a custom message.
        /// </summary>
        public void ShowLoading(string message = "Loading...")
        {
            if (loadingIndicator != null)
            {
                loadingIndicator.SetActive(true);
            }

            if (statusText != null)
            {
                statusText.text = message;
                statusText.color = pendingColor;
            }

            if (copyButton != null)
            {
                copyButton.interactable = false;
            }
        }

        /// <summary>
        /// Hides the loading indicator.
        /// </summary>
        public void HideLoading()
        {
            if (loadingIndicator != null)
            {
                loadingIndicator.SetActive(false);
            }
        }

        /// <summary>
        /// Shows an error message.
        /// </summary>
        public void ShowError(string message)
        {
            if (statusText != null)
            {
                statusText.text = message;
                statusText.color = errorColor;
            }

            if (loadingIndicator != null)
            {
                loadingIndicator.SetActive(false);
            }
        }
        #endregion

        #region Copy Functionality
        /// <summary>
        /// Copies the full wallet address to the system clipboard.
        /// </summary>
        public void CopyAddressToClipboard()
        {
            if (OpenfortManager.Instance == null || !OpenfortManager.Instance.IsWalletReady)
            {
                Debug.LogWarning("[WalletDisplay] Cannot copy: wallet not ready");
                return;
            }

            string address = OpenfortManager.Instance.WalletAddress;

            // Copy to clipboard
            GUIUtility.systemCopyBuffer = address;
            Debug.Log($"[WalletDisplay] Address copied: {address}");

            // Show visual feedback
            StartCoroutine(ShowCopiedFeedback());
        }

        private IEnumerator ShowCopiedFeedback()
        {
            if (statusText == null)
            {
                yield break;
            }

            _isCopyFeedbackActive = true;
            _originalStatusText = statusText.text;
            Color originalColor = statusText.color;

            statusText.text = "Copied!";
            statusText.color = readyColor;

            yield return new WaitForSeconds(copiedFeedbackDuration);

            // Only restore if wallet is still ready
            if (OpenfortManager.Instance != null && OpenfortManager.Instance.IsWalletReady)
            {
                statusText.text = _originalStatusText;
                statusText.color = originalColor;
            }

            _isCopyFeedbackActive = false;
        }
        #endregion

        #region Hover/Tooltip (Optional)
        /// <summary>
        /// Shows the full wallet address.
        /// Call this on pointer enter for hover effect.
        /// </summary>
        public void ShowFullAddress()
        {
            if (!showFullAddressOnHover || !OpenfortManager.Instance.IsWalletReady)
            {
                return;
            }

            if (addressText != null)
            {
                addressText.text = OpenfortManager.Instance.WalletAddress;
            }
        }

        /// <summary>
        /// Shows the truncated wallet address.
        /// Call this on pointer exit.
        /// </summary>
        public void ShowTruncatedAddress()
        {
            if (!OpenfortManager.Instance.IsWalletReady)
            {
                return;
            }

            if (addressText != null)
            {
                addressText.text = OpenfortManager.TruncateAddress(OpenfortManager.Instance.WalletAddress);
            }
        }
        #endregion

        #region Public Utility Methods
        /// <summary>
        /// Gets the current display state as a string.
        /// Useful for debugging or analytics.
        /// </summary>
        public string GetDisplayState()
        {
            if (OpenfortManager.Instance == null)
            {
                return "NoManager";
            }

            if (OpenfortManager.Instance.IsWalletReady)
            {
                return "WalletReady";
            }

            if (AuthManager.Instance != null && AuthManager.Instance.IsLoggedIn)
            {
                return "WalletPending";
            }

            return "Disconnected";
        }
        #endregion
    }
}
