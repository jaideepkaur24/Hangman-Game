using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject mainMenuPanel;              // Main Menu (Play, Select Category, Settings, Exit)
    public GameObject selectionCategoryPanel;     // Category Selection Panel
    public GameObject settingsPanel;              // Settings Panel

    [Header("Category Buttons")]
    public Button animalsButton;
    public Button fruitsButton;
    public Button moviesButton;
    public Button countriesButton;
    public Button backButton;                     // Back button in category panel

    [Header("Settings Buttons")]
    public Button musicButton;
    public Button soundButton;
    public Button settingsBackButton;

    [Header("Main Menu Buttons")]
    public Button playButton;
    public Button categoryButton;
    public Button settingsButton;
    public Button exitButton;

    [Header("Scene Settings")]
    public string gameplaySceneName = "GameScene"; // Your gameplay scene name

    private bool isMusicOn = true;
    private bool isSoundOn = true;

    void Start()
    {
        // Panels visibility
        mainMenuPanel.SetActive(true);
        selectionCategoryPanel.SetActive(false);
        settingsPanel.SetActive(false);

        // Play background music
        AudioManager.Instance?.PlayBackgroundMusic();

        // Main Menu Buttons
        if (playButton != null) playButton.onClick.AddListener(PlayGame);
        if (categoryButton != null) categoryButton.onClick.AddListener(OpenCategorySelection);
        if (settingsButton != null) settingsButton.onClick.AddListener(OpenSettings);
        if (exitButton != null) exitButton.onClick.AddListener(ExitGame);

        // Category Buttons
        if (animalsButton != null) animalsButton.onClick.AddListener(() => SelectCategory("Animals"));
        if (fruitsButton != null) fruitsButton.onClick.AddListener(() => SelectCategory("Fruits"));
        if (moviesButton != null) moviesButton.onClick.AddListener(() => SelectCategory("Movies"));
        if (countriesButton != null) countriesButton.onClick.AddListener(() => SelectCategory("Countries"));
        if (backButton != null) backButton.onClick.AddListener(BackToMainMenu);

        // Settings Buttons
        if (musicButton != null) musicButton.onClick.AddListener(ToggleMusic);
        if (soundButton != null) soundButton.onClick.AddListener(ToggleSound);
        if (settingsBackButton != null) settingsBackButton.onClick.AddListener(CloseSettings);
    }

    // ======================
    // MAIN MENU BUTTONS
    // ======================

    public void PlayGame()
    {
        AudioManager.Instance?.PlayClick();
        AudioManager.Instance?.StopBackgroundMusic();
        SceneManager.LoadScene(gameplaySceneName);
    }

    public void ExitGame()
    {
        AudioManager.Instance?.PlayClick();
        ResetProgress();
        Debug.Log("Exit button clicked. Quitting the game...");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private void ResetProgress()
    {
        PlayerPrefs.DeleteKey("DidWin");
        PlayerPrefs.DeleteKey("LastScore");
        PlayerPrefs.DeleteKey("LastWord");
        PlayerPrefs.DeleteKey("LastCategory");

        PlayerPrefs.DeleteKey("Best_Animals");
        PlayerPrefs.DeleteKey("Best_Fruits");
        PlayerPrefs.DeleteKey("Best_Movies");
        PlayerPrefs.DeleteKey("Best_Countries");
        PlayerPrefs.Save();
        Debug.Log("Progress reset: all scores cleared.");
    }

    // ======================
    // CATEGORY SELECTION
    // ======================

    public void OpenCategorySelection()
    {
        AudioManager.Instance?.PlayClick();
        mainMenuPanel.SetActive(false);
        selectionCategoryPanel.SetActive(true);
    }

    public void BackToMainMenu()
    {
        AudioManager.Instance?.PlayClick();
        selectionCategoryPanel.SetActive(false);
        settingsPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    public void SelectCategory(string categoryName)
    {
        AudioManager.Instance?.PlayClick();
        AudioManager.Instance?.StopBackgroundMusic();

        Debug.Log("Selected Category: " + categoryName);

        PlayerPrefs.SetString("SelectedCategory", categoryName);
        PlayerPrefs.Save();

        SceneManager.LoadScene(gameplaySceneName);
    }

    // ======================
    // SETTINGS PANEL
    // ======================

    public void OpenSettings()
    {
        AudioManager.Instance?.PlayClick();
        mainMenuPanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    private void CloseSettings()
    {
        AudioManager.Instance?.PlayClick();
        settingsPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    private void ToggleMusic()
    {
        AudioManager.Instance?.PlayClick();

        isMusicOn = !isMusicOn;

        if (isMusicOn)
            AudioManager.Instance?.PlayBackgroundMusic();
        else
            AudioManager.Instance?.StopBackgroundMusic();
    }

    private void ToggleSound()
    {
        AudioManager.Instance?.PlayClick();

        isSoundOn = !isSoundOn;
        AudioListener.volume = isSoundOn ? 1 : 0;
    }
}
