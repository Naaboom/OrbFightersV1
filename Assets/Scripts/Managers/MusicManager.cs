using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;

    [Header("Audio Clips")]
    public AudioClip menuMusic;
    public AudioClip battleMusic;
    public AudioClip intenseMusic;

    [Header("Settings")]
    [Range(0f, 1f)] public float musicVolume = 0.5f;
    public float fadeDuration = 2f;

    private AudioSource currentSource;
    private AudioSource nextSource;
    private bool isFading = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // two audio sources for crossfades
            currentSource = gameObject.AddComponent<AudioSource>();
            nextSource = gameObject.AddComponent<AudioSource>();

            currentSource.loop = true;
            nextSource.loop = true;

            currentSource.volume = 0;
            nextSource.volume = 0;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        // start with menu music
        PlayMusic(menuMusic, instant: true);
    }

    // crossfade between music
    public void PlayMusic(AudioClip newClip, bool instant = false)
    {
        if (newClip == null || isFading) return;

        if (instant)
        {
            currentSource.clip = newClip;
            currentSource.volume = musicVolume;
            currentSource.Play();
            return;
        }

        StartCoroutine(CrossfadeCoroutine(newClip));
    }

    private IEnumerator CrossfadeCoroutine(AudioClip newClip)
    {
        isFading = true;

        // swap sources
        nextSource.clip = newClip;
        nextSource.Play();

        float time = 0f;

        while (time < fadeDuration)
        {
            float t = time / fadeDuration;
            currentSource.volume = Mathf.Lerp(musicVolume, 0f, t);
            nextSource.volume = Mathf.Lerp(0f, musicVolume, t);
            time += Time.deltaTime;
            yield return null;
        }

        // finish fade
        currentSource.volume = 0f;
        nextSource.volume = musicVolume;

        currentSource.Stop();

        // swap references
        AudioSource temp = currentSource;
        currentSource = nextSource;
        nextSource = temp;

        isFading = false;
    }

    // for fade out to no music
    public void FadeOut(float duration)
    {
        StartCoroutine(FadeOutCoroutine(duration));
    }

    private IEnumerator FadeOutCoroutine(float duration)
    {
        float startVolume = currentSource.volume;

        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            currentSource.volume = Mathf.Lerp(startVolume, 0, t / duration);
            yield return null;
        }

        currentSource.volume = 0;
        currentSource.Stop();
    }

    public void FadeToMenuMusic()
    {
        if (menuMusic == null)
        {
            Debug.LogWarning("Menu music not assigned in MusicManager!");
            return;
        }

        // stop ongoing fade or crossfades
        StopAllCoroutines();

        // crossfade from stuff thats playing to menuMusic
        StartCoroutine(CrossfadeCoroutine(menuMusic));
    }

}
