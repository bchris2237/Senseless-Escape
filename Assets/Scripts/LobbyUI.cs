using UnityEngine;
using UnityEngine.UI;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using TMPro;

public class LobbyUI : MonoBehaviour
{
    [Header("UI Panels & Buttons")]
    [SerializeField] private GameObject lobbyPanel;
    [SerializeField] private Button hostButton;
    [SerializeField] private Button clientButton;
    [SerializeField] private Button startButton;
    [SerializeField] private Button backButton;
    [SerializeField] private TMP_InputField ipInputField;
    [SerializeField] private TextMeshProUGUI statusText;

    [Header("Scene Management")]
    [SerializeField] private string gameplaySceneName = "SampleScene";

    private void Awake()
    {
        if (hostButton != null) hostButton.onClick.AddListener(OnHostClicked);
        if (clientButton != null) clientButton.onClick.AddListener(OnClientClicked);
        if (startButton != null) startButton.onClick.AddListener(OnStartGameClicked);
        if (backButton != null) backButton.onClick.AddListener(OnBackClicked);

        // UI state: show IP input by default, hide Start button until connected
        if (ipInputField != null) ipInputField.gameObject.SetActive(true);
        if (statusText != null) statusText.text = "Enter host IP or click Host";
        if (startButton != null) startButton.gameObject.SetActive(false);
    }

    private void Start()
    {
        UpdateStatus("Ready — Host or join via IP");
    }

    public void OnHostClicked()
    {
        if (NetworkManager.Singleton != null)
        {
            bool success = NetworkManager.Singleton.StartHost();
            if (success)
            {
                // Get IP from the transport's connection data
                var transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
                string hostIP = transport != null ? transport.ConnectionData.Address : "localhost";
                UpdateStatus($"Host started! IP: {hostIP}");
                if (startButton != null) startButton.gameObject.SetActive(true);
                if (ipInputField != null) ipInputField.gameObject.SetActive(false);
                if (clientButton != null) clientButton.gameObject.SetActive(false);
                if (hostButton != null) hostButton.gameObject.SetActive(false);
            }
            else
            {
                UpdateStatus("Failed to start host.");
            }
        }
    }

    public void OnClientClicked()
    {
        if (NetworkManager.Singleton != null)
        {
            // Use IP from input field, or default to 127.0.0.1
            string ip = ipInputField != null ? ipInputField.text.Trim() : "127.0.0.1";
            if (string.IsNullOrEmpty(ip)) ip = "127.0.0.1";

            // Set the client's connection data via the transport
            var transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
            if (transport != null)
            {
                transport.ConnectionData.Address = ip;
                transport.ConnectionData.Port = 7777;
            }

            bool success = NetworkManager.Singleton.StartClient();
            if (success)
            {
                UpdateStatus($"Connecting to {ip}...");
                if (hostButton != null) hostButton.gameObject.SetActive(false);
                if (clientButton != null) clientButton.gameObject.SetActive(false);
                if (startButton != null) startButton.gameObject.SetActive(true);
            }
            else
            {
                UpdateStatus($"Failed to connect to {ip}.");
            }
        }
    }

    public void OnStartGameClicked()
    {
        if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsServer)
        {
            UpdateStatus("Starting game...");
            NetworkManager.Singleton.SceneManager.LoadScene(gameplaySceneName, UnityEngine.SceneManagement.LoadSceneMode.Single);
        }
    }

    public void OnBackClicked()
    {
        if (NetworkManager.Singleton != null && (NetworkManager.Singleton.IsClient || NetworkManager.Singleton.IsServer))
        {
            NetworkManager.Singleton.Shutdown();
        }
        ResetLobbyUI();
    }

    private void UpdateStatus(string message)
    {
        if (statusText != null) statusText.text = message;
        Debug.Log($"[LobbyUI]: {message}");
    }

    private void ResetLobbyUI()
    {
        if (lobbyPanel != null) lobbyPanel.SetActive(true);
        if (hostButton != null) hostButton.gameObject.SetActive(true);
        if (clientButton != null) clientButton.gameObject.SetActive(true);
        if (ipInputField != null) ipInputField.gameObject.SetActive(true);
        if (startButton != null) startButton.gameObject.SetActive(false);
        SetButtonsInteractable(true);
        UpdateStatus("Ready — Host or join via IP");
    }

    private void SetButtonsInteractable(bool interactable)
    {
        if (hostButton != null) hostButton.interactable = interactable;
        if (clientButton != null) clientButton.interactable = interactable;
    }

    private void OnDestroy()
    {
        if (hostButton != null) hostButton.onClick.RemoveListener(OnHostClicked);
        if (clientButton != null) clientButton.onClick.RemoveListener(OnClientClicked);
        if (startButton != null) startButton.onClick.RemoveListener(OnStartGameClicked);
        if (backButton != null) backButton.onClick.RemoveListener(OnBackClicked);
    }
}