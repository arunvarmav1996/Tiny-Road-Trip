using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Tooltip("Hidden in browser builds, where a page cannot close itself.")]
    [SerializeField] private GameObject quitButton;

    [Header("Main menu scene only")]
    [SerializeField] private GameObject settingsPanel;
    [Tooltip("\"Leaving already?\" popup, opened by Android Back / Escape.")]
    [SerializeField] private GameObject exitPanel;
    [Tooltip("Hidden while Privacy Policy Url is empty.")]
    [SerializeField] private GameObject privacyButton;
    [SerializeField] private string privacyPolicyUrl = "";

    private void Awake()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        if (quitButton != null) quitButton.SetActive(false);
#endif
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (exitPanel != null) exitPanel.SetActive(false);
        if (privacyButton != null) privacyButton.SetActive(!string.IsNullOrEmpty(privacyPolicyUrl));
    }

    private void Update()
    {
        // The gameplay scene also has this component (for its Close button); Back is PauseManager's job there.
        if (exitPanel == null || !Input.GetKeyDown(KeyCode.Escape)) return;
        Back();
    }

    // Android Back: closes whatever is open, otherwise asks before leaving the game.
    public void Back()
    {
        if (settingsPanel != null && settingsPanel.activeSelf) CloseSettings();
        else if (exitPanel.activeSelf) CloseExit();
#if !UNITY_WEBGL || UNITY_EDITOR
        else exitPanel.SetActive(true);
#endif
    }

    public void OpenSettings() => settingsPanel.SetActive(true);
    public void CloseSettings() => settingsPanel.SetActive(false);
    public void CloseExit() => exitPanel.SetActive(false);
    public void OpenPrivacyPolicy() => Application.OpenURL(privacyPolicyUrl);

    public void PlayGame()
    {
        SceneManager.LoadScene(1);

    }

    public void Close()
    {
        Time.timeScale = 1.0f;
        SceneManager.LoadSceneAsync(0);
    }

    // Quit button. Application.Quit() does nothing in the Editor (stop Play mode instead)
    // and nothing in WebGL builds; Apple discourages quit buttons on iOS.
    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
