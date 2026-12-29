using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    private const string GameplaySceneName = "SampleScene";

    private Button playButton;
    private Button settingsButton;
    private Button quitButton;
    private Button quitConfirmButton;
    private Button quitCancelButton;
    private Button settingsBackButton;
    private GameObject settingsPanel;
    private GameObject quitPanel;

    private void EnsureReferences()
    {
        if (playButton != null) return;
        playButton = transform.Find("MainMenuPanel/PlayButton")?.GetComponent<Button>();

        if (settingsButton != null) return;
        settingsButton = transform.Find("MainMenuPanel/SettingButton")?.GetComponent<Button>();

        if (quitButton != null) return;
        quitButton = transform.Find("MainMenuPanel/QuitButton")?.GetComponent<Button>();

        if (quitConfirmButton != null) return;
        quitConfirmButton = transform.Find("MainMenuPanel/QuitPanel/Panel/QuitButton")?.GetComponent<Button>();

        if (quitCancelButton != null) return;
        quitCancelButton = transform.Find("MainMenuPanel/QuitPanel/Panel/CancelButton")?.GetComponent<Button>();

        if (settingsBackButton != null) return;
        settingsBackButton = transform.Find("MainMenuPanel/SettingsPanel/BackButton")?.GetComponent<Button>();

        if (settingsPanel != null) return;
        settingsPanel = transform.Find("MainMenuPanel/SettingsPanel")?.gameObject;

        if (quitPanel != null) return;
        quitPanel = transform.Find("MainMenuPanel/QuitPanel")?.gameObject;
    }

    private void Awake()
    {
        EnsureReferences();

        playButton.onClick.AddListener(LoadGameplayScene);
        settingsButton.onClick.AddListener(ShowSettings);
        quitButton.onClick.AddListener(ShowQuitConfirmation);
        settingsBackButton.onClick.AddListener(HideSettings);
        quitConfirmButton.onClick.AddListener(QuitGame);
        quitCancelButton.onClick.AddListener(HideQuitConfirmation);
    }

    private void LoadGameplayScene() => SceneManager.LoadScene(GameplaySceneName);
    private void ShowSettings() => settingsPanel.SetActive(true);
    private void HideSettings() => settingsPanel.SetActive(false);
    private void ShowQuitConfirmation() => quitPanel.SetActive(true);
    private void HideQuitConfirmation() => quitPanel.SetActive(false);
    private void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}