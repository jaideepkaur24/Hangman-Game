using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class LetterButton : MonoBehaviour
{
    public char letter;
    private Button button;
    private GameManager gameManager;
    private RectTransform rectTransform;
    private Tween currentTween;

    void Start()
    {
        button = GetComponent<Button>();
        rectTransform = GetComponent<RectTransform>();
        gameManager = FindObjectOfType<GameManager>();

        button.onClick.AddListener(OnClick);
    }

    void OnClick()
    {
        // Play click sound
        AudioManager.Instance?.PlayClick();

        // Stop any existing tween safely
        currentTween?.Kill();

        // ✅ Safety check to ensure the object still exists before animating
        if (rectTransform == null || !gameObject.activeInHierarchy)
            return;

        // Squish animation (safe DOTween version)
        currentTween = rectTransform
            .DOScale(0.9f, 0.1f)
            .SetEase(Ease.OutQuad)
            .OnComplete(() =>
            {
                if (rectTransform != null && gameObject.activeInHierarchy)
                    rectTransform.DOScale(1f, 0.2f).SetEase(Ease.OutBack);
            });

        // Vibrate (haptic feedback)
        TriggerHaptic();

        // Guess logic
        gameManager.GuessLetter(letter);

        // Disable button after click
        button.interactable = false;
    }

    private void TriggerHaptic()
    {
#if UNITY_ANDROID || UNITY_IOS
        Handheld.Vibrate();
#endif
    }

    void OnDestroy()
    {
        // ✅ Ensure tween is killed if object is destroyed
        currentTween?.Kill();
    }
}
