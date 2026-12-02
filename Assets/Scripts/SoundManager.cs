using System.Collections.Generic;
using UnityEngine;

// S'encarrega de tots els sons del joc. Els sons estan a Resources/Sounds
public class SoundManager : MonoBehaviour
{
    private static SoundManager instance;

    public float masterVolume = 0.5f;

    private AudioSource source;
    private Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();

    // volum de cada so perque cap molesti massa
    private Dictionary<string, float> volumes = new Dictionary<string, float>()
    {
        { "bounce", 0.4f },
        { "paddle", 0.6f },
        { "brickHit", 0.6f },
        { "brickBreak", 0.7f },
        { "powerUp", 0.8f },
        { "extraLife", 0.8f },
        { "loseLife", 0.8f },
        { "levelComplete", 0.8f },
        { "gameOver", 0.8f },
        { "click", 0.6f }
    };

    public static void Play(string name)
    {
        if (instance == null)
        {
            GameObject go = new GameObject("SoundManager");
            instance = go.AddComponent<SoundManager>();
            DontDestroyOnLoad(go);
        }
        instance.PlaySound(name);
    }

    void Awake()
    {
        source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.volume = masterVolume;
    }

    private void PlaySound(string name)
    {
        if (!clips.ContainsKey(name))
        {
            clips[name] = Resources.Load<AudioClip>("Sounds/" + name);
        }

        AudioClip clip = clips[name];
        if (clip == null)
        {
            Debug.LogWarning("No s'ha trobat el so " + name);
            return;
        }

        float volume = 1f;
        if (volumes.ContainsKey(name))
        {
            volume = volumes[name];
        }
        source.PlayOneShot(clip, volume);
    }
}
