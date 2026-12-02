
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

    [Header("Menu Sounds")]
    public AudioClip menuClickSound;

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

    void PlaySound(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }
}
