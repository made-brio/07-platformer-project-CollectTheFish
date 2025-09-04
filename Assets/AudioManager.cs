using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public AudioSource bgmSource;
    public AudioSource bgmLoseSource;
    public AudioSource bgmWinSource;
    public AudioSource bgmJumpSource;

    public AudioClip jumpSFX;

    private void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Optional: Persist across scenes
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
       PlayBGM();
    }

    public void PlayJumpSFX()
    {
        if (jumpSFX != null && bgmJumpSource != null)
        {
            bgmJumpSource.PlayOneShot(jumpSFX);
        }
    }
    private void StopAllMusic()
    {
        if (bgmSource != null) bgmSource.Stop();
        if (bgmLoseSource != null) bgmLoseSource.Stop();
        if (bgmWinSource != null) bgmWinSource.Stop();
    }

    public void PlayBGM()
    {
        StopAllMusic();
        if (bgmSource != null)
        {
            bgmSource.loop = true;
            bgmSource.Play();
        }
    }

    public void PlayWinMusic()
    {
        StopAllMusic();
        if (bgmWinSource != null)
        {
            bgmWinSource.loop = false;
            bgmWinSource.Play();
        }
    }

    public void PlayGameOverMusic()
    {
        StopAllMusic();
        if (bgmLoseSource != null)
        {
            bgmLoseSource.loop = false;
            bgmLoseSource.Play();
        }
    }

}
