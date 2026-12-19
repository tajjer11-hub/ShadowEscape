using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Created automatically at game start. Clips are loaded from Assets/Resources/Audio.
public class AudioManager : MonoBehaviour
{
    private static AudioManager instance;
    private AudioSource music;
    private AudioSource sfx;
    private string currentMusic = "";
    private readonly Dictionary<string, AudioClip> cache = new Dictionary<string, AudioClip>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Boot()
    {
        if (instance != null) return;
        GameObject go = new GameObject("AudioManager");
        instance = go.AddComponent<AudioManager>();
        DontDestroyOnLoad(go);
    }

    private void Awake()
    {
        music = gameObject.AddComponent<AudioSource>();
        music.loop = true;
        music.playOnAwake = false;
        music.volume = 0.4f;

        sfx = gameObject.AddComponent<AudioSource>();
        sfx.playOnAwake = false;

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private AudioClip Get(string clipName)
    {
        AudioClip clip;
        if (!cache.TryGetValue(clipName, out clip))
        {
            clip = Resources.Load<AudioClip>("Audio/" + clipName);
            cache[clipName] = clip;
        }
        return clip;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        string track = "music_menu";
        if (scene.name == "Level01") track = "music_level1";
        else if (scene.name == "Level02") track = "music_level2";

        if (track != currentMusic)
        {
            currentMusic = track;
            music.clip = Get(track);
            if (music.clip != null) music.Play();
        }

        if (scene.name == "Win") Play("win");
        else if (scene.name == "Lose") Play("lose");
    }

    public static void Play(string clipName, float volume = 1f)
    {
        if (instance == null) return;
        AudioClip clip = instance.Get(clipName);
        if (clip != null) instance.sfx.PlayOneShot(clip, volume);
    }
}
