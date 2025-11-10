using UnityEngine;

public class HangmanManager : MonoBehaviour
{
    [Header("Hangman Parts (order matters)")]
    public GameObject[] hangmanParts; // 🔹 Assign in Inspector: Head → Body → LeftArm → RightArm → LeftLeg → RightLeg

    private int currentPart = 0;

    void Start()
    {
        ResetHangman();
    }

    // Hide all parts when game starts or restarts
    public void ResetHangman()
    {
        currentPart = 0;

        if (hangmanParts == null || hangmanParts.Length == 0)
        {
            Debug.LogWarning("No hangman parts assigned to HangmanManager!");
            return;
        }

        foreach (GameObject part in hangmanParts)
        {
            if (part != null)
                part.SetActive(false);
        }
    }

    // Show the next hangman part when the player guesses wrong
    public void ShowNextPart()
    {
        if (hangmanParts == null || hangmanParts.Length == 0)
            return;

        if (currentPart < hangmanParts.Length)
        {
            hangmanParts[currentPart].SetActive(true);
            currentPart++;
        }
    }
}
