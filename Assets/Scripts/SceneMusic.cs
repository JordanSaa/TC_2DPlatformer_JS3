using System.Collections;
using UnityEngine;


public class SceneMusic : MonoBehaviour
{
public AudioClip m_Music;
public AudioClip m_Ambience;
[Range(0f, 1f)] public float m_MusicVolume = 0.6f;
[Range(0f, 1f)] public float m_AmbienceVolume = 0.4f;
public float m_FadeTime = 1f;

static SceneMusic s_Player;    // the one that survives scene loads
AudioSource m_MusicSource;
AudioSource m_AmbienceSource;

    void Awake()
    {
        if (s_Player == null)
        {
            s_Player = this;
            DontDestroyOnLoad(gameObject);
            m_MusicSource = MakeSource();
            m_AmbienceSource = MakeSource();
        }

        s_Player.Switch(this);

        // This scene's copy is no longer needed once it has passed on its settings
        if (s_Player != this)
        {
            Destroy(gameObject);
        }
    }

    AudioSource MakeSource()
    {
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.loop = true;
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        source.volume = 0f;
        return source;
    }

    void Switch(SceneMusic scene)
    {
        StopAllCoroutines();
        StartCoroutine(Fade(m_MusicSource, scene.m_Music, scene.m_MusicVolume, scene.m_FadeTime));
        StartCoroutine(Fade(m_AmbienceSource, scene.m_Ambience, scene.m_AmbienceVolume, scene.m_FadeTime));
    }

    IEnumerator Fade(AudioSource source, AudioClip clip, float volume, float time)
    {
        // Same track as before: don't restart it, just adjust the volume
        if (source.clip == clip)
        {
            yield return FadeVolume(source, volume, time);
            yield break;
        }

        if (source.isPlaying)
        {
            yield return FadeVolume(source, 0f, time);
        }

        source.clip = clip;
        if (clip != null)
        {
            source.Play();
            yield return FadeVolume(source, volume, time);
        }
        else
        {
            source.Stop();
        }
    }

    // Fades still run while the game is paused
    IEnumerator FadeVolume(AudioSource source, float target, float time)
    {
        float start = source.volume;
        for (float t = 0f; t < time; t += Time.unscaledDeltaTime)
        {
            source.volume = Mathf.Lerp(start, target, t / time);
            yield return null;
        }
        source.volume = target;
    }
}
