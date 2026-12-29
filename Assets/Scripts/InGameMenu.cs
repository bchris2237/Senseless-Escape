using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class InGameMenu : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private KeyCode menuKey = KeyCode.M;

    private void Awake()
    {
        // Ensure cursor is visible and unlocked when entering menu
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    private void Update()
    {
        if (Input.GetKeyDown(menuKey))
        {
            LoadMainMenu();
        }
    }

    private void LoadMainMenu()
    {
        // Load the Main Menu scene by name (registered in Build Settings)
        SceneManager.LoadScene("Main Menu");
    }
}