using UnityEngine;
using UnityEngine.Audio;
using System.Collections;
using UnityEngine.SceneManagement;
using System;
using TinyRoadTrip.Gameplay;



public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    public Sounds[] sounds;

    // Sound effects only; music is played by MusicPlayer.


    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }


        foreach (Sounds s in sounds)
        {

            if (s.clip == null)
            {
                Debug.LogWarning($"AudioManager: Sound '{s.name}' has no Audioclip assigned!");
                continue;
            }

            s.source = gameObject.AddComponent<AudioSource>();
            s.source.clip = s.clip;
            s.source.pitch = s.pitch;
            s.source.volume = s.volume;
            s.source.loop = s.loop;


        }

        GameSettings.Changed += ApplySettings;
        ApplySettings();

    }

    private void OnDestroy()
    {
        GameSettings.Changed -= ApplySettings;
    }

    private void ApplySettings()
    {
        foreach (Sounds s in sounds)
        {
            if (s.source != null) s.source.mute = !GameSettings.Effects;
        }
    }

    public void Start()
    {


    }


    public void Play(string name)
    {
        if (sounds == null) return;


        Sounds s = Array.Find(sounds, sound => sound.name == name);

        if (s == null)
        {
            Debug.LogWarning($"AudioManager: Sound '{name}' not found!");
            return;
        }


        s.source.Play();


    }

    public void Stop(string name)
    {
        if (sounds == null) return;

        Sounds s = Array.Find(sounds, sound => sound.name == name);

        if (s == null)
        {
            Debug.LogWarning($"AudioManager: Sound '{name}' not found!");
            return;
        }

        s.source.Stop();

    }
}







