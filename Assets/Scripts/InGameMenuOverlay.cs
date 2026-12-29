using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class InGameMenuOverlay : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private KeyCode menuKey = KeyCode.M;
    [SerializeField] private GameObject mainMenuCanvas;

    private bool isMenuOpen = false;

    private void Awake()
    {
        // Try to find the Main Menu Canvas in the scene hierarchy
        if (mainMenuCanvas == null)
        {
            // Look for a Canvas named "MainMenuCanvas" or similar
            mainMenuCanvas = GameObject.Find("MainMenuCanvas");

            // If not found by name, try to find the Canvas from the Main Menu scene setup
            if (mainMenuCanvas == null)
            {
                var canvas = GameObject.Find("Canvas");
                if (canvas != null)
                {
                    // Try to find the MainMenuPanel or SettingsPanel as a child
                    mainMenuCanvas = canvas.transform.Find("MainMenuPanel")?.gameObject;
                }
            }
        }

        // Ensure cursor is visible and unlocked for clicking UI buttons
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    private void Update()
    {
        if (Input.GetKeyDown(menuKey))
        {
            ToggleMenu();
        }
    }

    private void ToggleMenu()
    {
        isMenuOpen = !isMenuOpen;

        if (isMenuOpen && mainMenuCanvas != null)
        {
            // Show the Main Menu UI overlay
            mainMenuCanvas.SetActive(true);

            // Don't pause the game - just show the UI
            // Cursor stays visible and unlocked for clicking buttons
            Debug.Log("InGameMenuOverlay: Main Menu UI opened (M was pressed)");
        }
        else if (mainMenuCanvas != null)
        {
            // Hide the Main Menu UI overlay
            mainMenuCanvas.SetActive(false);

            Debug.Log("InGameMenuOverlay: Main Menu UI closed (M was pressed or Back clicked)");
        }
        else
        {
            Debug.LogWarning("InGameMenuOverlay: mainMenuCanvas reference is null! " +
                "Assign it in the Inspector or ensure a GameObject named 'MainMenuCanvas' exists in the scene.");
        }
    }

    // Public methods for the Main Menu buttons to call
    public void OnPlayButton()
    {
        Debug.Log("Play button clicked - loading gameplay scene");
        SceneManager.LoadScene("SampleScene");
    }

    public void OnSettingsButton()
    {
        Debug.Log("Settings button clicked - to be implemented");
        // Could toggle a settings sub-panel here
    }

    public void OnQuitButton()
    {
        Debug.Log("Quit button clicked - exiting application");
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }

    public void OnBackButton()
    {
        ToggleMenu();
    }
}