using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicHandler : MonoBehaviour
{
    public static MusicHandler Instance { get; private set; }

    [System.Serializable]
    public struct NamedMusicClip
    {
        public string name;
        public AudioClip clip;
    }

    [Header("Music Clips")]
    public List<NamedMusicClip> musicClips;

    [Header("Settings")]
    public float fadeDuration = 1.5f;

    private Dictionary<string, AudioClip> musicMap;
    public AudioSource audioSource;
    private Coroutine currentFadeCoroutine;

    private void Awake()
    {
        // Singleton-Initialisierung
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject); // Optional: Musik bleibt beim Szenenwechsel erhalten

        audioSource = GetComponentInChildren<AudioSource>();
        if (audioSource == null)
        {
            Debug.LogError("MusicHandler braucht einen AudioSource als Kindobjekt.");
            return;
        }

        // Clips in Dictionary umwandeln
        musicMap = new Dictionary<string, AudioClip>();
        foreach (var entry in musicClips)
        {
            if (!musicMap.ContainsKey(entry.name))
                musicMap.Add(entry.name, entry.clip);
        }

        SwitchToMusic("menue");
    }

    public void SwitchToMusic(string musicName)
    {
        if (!musicMap.ContainsKey(musicName))
        {
            Debug.LogWarning($"Musik '{musicName}' wurde nicht gefunden.");
            return;
        }

        AudioClip newClip = musicMap[musicName];

        if (audioSource.clip == newClip)
            return;

        if (currentFadeCoroutine != null)
            StopCoroutine(currentFadeCoroutine);

        currentFadeCoroutine = StartCoroutine(FadeToNewClip(newClip));
    }

    private IEnumerator FadeToNewClip(AudioClip newClip)
    {
        float time = 0f;
        float startVolume = audioSource.volume;

        // Fade out
        while (time < fadeDuration)
        {
            audioSource.volume = Mathf.Lerp(startVolume, 0f, time / fadeDuration);
            time += Time.deltaTime;
            yield return null;
        }

        audioSource.volume = 0f;
        audioSource.clip = newClip;
        audioSource.Play();

        // Fade in
        time = 0f;
        while (time < fadeDuration)
        {
            audioSource.volume = Mathf.Lerp(0f, startVolume, time / fadeDuration);
            time += Time.deltaTime;
            yield return null;
        }

        audioSource.volume = startVolume;
    }
}
