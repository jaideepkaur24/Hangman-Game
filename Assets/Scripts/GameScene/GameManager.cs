using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    [Header("References")]
    public HangmanManager hangmanManager;
    private WordDatabase wordDatabase;

    [Header("UI Elements")]
    public TMP_Text wordDisplay;
    public TMP_Text livesDisplay;
    public TMP_Text scoreDisplay;
    public Button hintButton;

    [Header("Game Settings")]
    public int lives = 6;
    public int score = 0;
    private bool hintUsed = false;

    private string currentWord;
    private char[] displayedWord;

    void Start()
    {
        wordDatabase = FindObjectOfType<WordDatabase>();
        string selectedCategory = PlayerPrefs.GetString("SelectedCategory", "Animals");

        if (wordDatabase != null)
            currentWord = wordDatabase.GetRandomWord(selectedCategory).ToUpper();
        else
            currentWord = "PLACEHOLDER";

        InitializeGame();

        if (hintButton != null)
            hintButton.onClick.AddListener(ShowHint);
    }

    void InitializeGame()
    {
        displayedWord = new char[currentWord.Length];
        for (int i = 0; i < currentWord.Length; i++)
            displayedWord[i] = char.IsLetter(currentWord[i]) ? '_' : currentWord[i];

        UpdateUI();

        hangmanManager?.ResetHangman();
        hintUsed = false;
        if (hintButton != null) hintButton.interactable = true;
    }

    public void GuessLetter(char letter)
    {
        bool correct = false;

        for (int i = 0; i < currentWord.Length; i++)
        {
            if (currentWord[i] == letter)
            {
                displayedWord[i] = letter;
                correct = true;
                score += 10;
            }
        }

        if (correct)
        {
            AudioManager.Instance?.PlayCorrect();  // Play correct sound
        }
        else
        {
            lives--;
            hangmanManager?.ShowNextPart();
            AudioManager.Instance?.PlayWrong();    // Play wrong sound
        }

        UpdateUI();
        CheckGameOver();
    }

    void ShowHint()
    {
        if (hintUsed) return;

        List<int> hidden = new List<int>();
        for (int i = 0; i < displayedWord.Length; i++)
            if (displayedWord[i] == '_') hidden.Add(i);

        if (hidden.Count > 0)
        {
            int idx = Random.Range(0, hidden.Count);
            displayedWord[idx] = currentWord[idx];
            hintUsed = true;
            if (hintButton != null) hintButton.interactable = false;

            // Play correct sound for hint reveal
            AudioManager.Instance?.PlayCorrect();

            UpdateUI();
            CheckGameOver();
        }
    }

    void UpdateUI()
    {
        wordDisplay.text = string.Join(" ", displayedWord);
        livesDisplay.text = "Lives: " + lives;
        scoreDisplay.text = "Score: " + score;
    }

    void CheckGameOver()
    {
        string category = PlayerPrefs.GetString("SelectedCategory", "Unknown");

        if (lives <= 0)
        {
           // AudioManager.Instance?.PlayLose(); // Optional: play lose sound
            SaveResults(false, category);
        }
        else if (!System.Array.Exists(displayedWord, c => c == '_'))
        {
            score += 50;
           // AudioManager.Instance?.PlayWin(); // Optional: play win sound
            SaveResults(true, category);
        }
    }

    void SaveResults(bool didWin, string category)
    {
        // Save current result
        PlayerPrefs.SetInt("DidWin", didWin ? 1 : 0);
        PlayerPrefs.SetInt("LastScore", score);
        PlayerPrefs.SetString("LastWord", currentWord);
        PlayerPrefs.SetString("LastCategory", category);

        // Save best score per category
        int previousBest = PlayerPrefs.GetInt("Best_" + category, 0);
        if (score > previousBest)
            PlayerPrefs.SetInt("Best_" + category, score);

        PlayerPrefs.Save();

        SceneManager.LoadScene(2); // ResultScene
    }
}
