using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("Music Clips")]
    public AudioClip backgroundMusic;

    [Header("SFX Clips")]
    public AudioClip buttonClick;
    public AudioClip correctGuess;
    public AudioClip wrongGuess;
    public AudioClip winCheer;
    public AudioClip loseTone;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        PlayBackgroundMusic();
    }

    public void PlayBackgroundMusic()
    {
        if (backgroundMusic != null && !musicSource.isPlaying)
        {
            musicSource.clip = backgroundMusic;
            musicSource.loop = true;
            musicSource.Play();
        }
    }

    public void StopBackgroundMusic()
    {
        if (musicSource.isPlaying)
            musicSource.Stop();
    }

    public void PlayClick() => PlaySFX(buttonClick);
    public void PlayCorrect() => PlaySFX(correctGuess);
    public void PlayWrong() => PlaySFX(wrongGuess);
    public void PlayWin() => PlaySFX(winCheer);
    public void PlayLose() => PlaySFX(loseTone);

    private void PlaySFX(AudioClip clip)
    {
        if (clip != null)
            sfxSource.PlayOneShot(clip);
    }
}
