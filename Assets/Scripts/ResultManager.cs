using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class ResultManager : MonoBehaviour
{
    [Header("Screens")]
    public GameObject winScreen;
    public GameObject loseScreen;

    [Header("UI Elements")]
    public TMP_Text titleText;        // YOU WIN! / YOU LOSE
    public TMP_Text wordText;         // "The word was: ..."
    public TMP_Text scoreText;        // Score text (Win screen)

    [Header("Win Screen Categories")]
    public TMP_Text winAnimalsScore;
    public TMP_Text winFruitsScore;
    public TMP_Text winMoviesScore;
    public TMP_Text winCountriesScore;

    [Header("Lose Screen Categories")]
    public TMP_Text loseAnimalsScore;
    public TMP_Text loseFruitsScore;
    public TMP_Text loseMoviesScore;
    public TMP_Text loseCountriesScore;

    [Header("Buttons")]
    public Button nextButton;          // For Win Screen
    public Button tryAgainButton;      // For Lose Screen
    public Button mainMenuWinButton;   // Main Menu on Win Screen
    public Button mainMenuLoseButton;  // Main Menu on Lose Screen

    void Start()
    {
        bool didWin = PlayerPrefs.GetInt("DidWin", 0) == 1;
        int lastScore = PlayerPrefs.GetInt("LastScore", 0);
        string category = PlayerPrefs.GetString("LastCategory", "Unknown");
        string word = PlayerPrefs.GetString("LastWord", "???");

        winScreen.SetActive(didWin);
        loseScreen.SetActive(!didWin);

        if (didWin)
        {
            if (titleText != null) titleText.text = "YOU WIN!";
            if (wordText != null) wordText.text = "";
            if (scoreText != null) scoreText.text = "Score: " + lastScore;

            UpdateCategoryScores(winAnimalsScore, winFruitsScore, winMoviesScore, winCountriesScore);

            AudioManager.Instance?.PlayWin();
        }
        else
        {
            if (titleText != null) titleText.text = "YOU LOSE";
            if (wordText != null) wordText.text = "The word was: " + word;

            UpdateCategoryScores(loseAnimalsScore, loseFruitsScore, loseMoviesScore, loseCountriesScore);

            // Show last played category score
            switch (category)
            {
                case "Animals":
                    if (loseAnimalsScore != null) loseAnimalsScore.text = "Animals: " + lastScore;
                    break;
                case "Fruits":
                    if (loseFruitsScore != null) loseFruitsScore.text = "Fruits: " + lastScore;
                    break;
                case "Movies":
                    if (loseMoviesScore != null) loseMoviesScore.text = "Movies: " + lastScore;
                    break;
                case "Countries":
                    if (loseCountriesScore != null) loseCountriesScore.text = "Countries: " + lastScore;
                    break;
            }

            // Hide generic score text on Lose screen
            if (scoreText != null) scoreText.gameObject.SetActive(false);

            AudioManager.Instance?.PlayLose();
        }

        // Hook up buttons
        if (nextButton != null) nextButton.onClick.AddListener(() => OnButtonClick(1));
        if (tryAgainButton != null) tryAgainButton.onClick.AddListener(() => OnButtonClick(1));
        if (mainMenuWinButton != null) mainMenuWinButton.onClick.AddListener(() => OnButtonClick(0));
        if (mainMenuLoseButton != null) mainMenuLoseButton.onClick.AddListener(() => OnButtonClick(0));
    }

    void UpdateCategoryScores(TMP_Text animals, TMP_Text fruits, TMP_Text movies, TMP_Text countries)
    {
        if (animals != null) animals.text = "Animals: " + PlayerPrefs.GetInt("Best_Animals", 0);
        if (fruits != null) fruits.text = "Fruits: " + PlayerPrefs.GetInt("Best_Fruits", 0);
        if (movies != null) movies.text = "Movies: " + PlayerPrefs.GetInt("Best_Movies", 0);
        if (countries != null) countries.text = "Countries: " + PlayerPrefs.GetInt("Best_Countries", 0);
    }

    private void OnButtonClick(int sceneIndex)
    {
        AudioManager.Instance?.PlayClick();
        StartCoroutine(LoadSceneAfterDelay(sceneIndex, 0.15f));
    }

    private IEnumerator LoadSceneAfterDelay(int sceneIndex, float delay)
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene(sceneIndex);
    }
}
