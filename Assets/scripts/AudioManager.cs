
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Sound Effects")]
    public AudioSource sfxSource;

    public AudioClip jumpSound;
    public AudioClip landSound;
    public AudioClip slideSound;
    public AudioClip orbCollectSound;
    public AudioClip goldCollectSound;
    public AudioClip timeSlowButtonSound;

    [Header("Menu Sounds")]
    public AudioClip menuClickSound;

    [Header("Background Music")]
    public AudioSource musicSource;
    public AudioClip backgroundMusic;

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
        }

        if (musicSource != null && backgroundMusic != null)
{
        musicSource.clip = backgroundMusic;
        musicSource.loop = true;
        musicSource.Play();
}
    }

    public void PlayJump()
    {
        PlaySound(jumpSound);
    }

    public void PlayLand()
    {
        PlaySound(landSound);
    }

    public void PlaySlide()
    {
        PlaySound(slideSound);
    }

    public void PlayGoldCollect()
    {
        PlaySound(goldCollectSound);
    }

    public void PlayOrbCollect()
    {
        PlaySound(orbCollectSound);
    }

    public void PlayMenuClick()
    {
        PlaySound(menuClickSound);
    }

    public void PlayTimeSlowClick()
    {
        PlaySound(timeSlowButtonSound);
    }

    void PlaySound(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }
}
