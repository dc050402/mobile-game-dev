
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

    private Coroutine pitchCoroutine;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

        if (musicSource != null && backgroundMusic != null)
        {
            musicSource.clip = backgroundMusic;
            musicSource.loop = true;
            musicSource.playOnAwake = false;
            musicSource.volume = 0.5f;
            musicSource.mute = false;
            musicSource.pitch = 1f;

            musicSource.Play();

            Debug.Log("MUSIC TEST: " + musicSource.isPlaying);
        }
        else
        {
            Debug.LogError("MUSIC TEST FAILED: Missing AudioSource or music clip!");
        }
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetSlowMotionMusic(bool slowed)
    {
        if (musicSource == null) return;

        if (pitchCoroutine != null)
            StopCoroutine(pitchCoroutine);

        pitchCoroutine = StartCoroutine(
            ChangeMusicPitch(slowed ? slowPitch : normalPitch)
        );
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
        pitchCoroutine = null;
    }

    public void PlayJump() { PlaySound(jumpSound); }
    public void PlayLand() { PlaySound(landSound); }
    public void PlaySlide() { PlaySound(slideSound); }
    public void PlayGoldCollect() { PlaySound(goldCollectSound); }
    public void PlayOrbCollect() { PlaySound(orbCollectSound); }
    public void PlayMenuClick() { PlaySound(menuClickSound); }
    public void PlayTimeSlowClick() { PlaySound(timeSlowButtonSound); }

    void PlaySound(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
            sfxSource.PlayOneShot(clip);
    }
}
