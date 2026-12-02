using UnityEngine;
using System.Collections;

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

    [Header("Music Slow Motion")]
    public float normalPitch = 1f;
    public float slowPitch = 0.7f;
    public float pitchChangeSpeed = 2f;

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

    public void SetSlowMotionMusic(bool slowed)
    {
        StopAllCoroutines();
        StartCoroutine(ChangeMusicPitch(slowed ? slowPitch : normalPitch));
    }

    IEnumerator ChangeMusicPitch(float targetPitch)
    {
        while (Mathf.Abs(musicSource.pitch - targetPitch) > 0.01f)
        {
            musicSource.pitch = Mathf.MoveTowards(
                musicSource.pitch,
                targetPitch,
                pitchChangeSpeed * Time.unscaledDeltaTime
            );

            yield return null;
        }

        musicSource.pitch = targetPitch;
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
