using UnityEngine;

namespace TinyRoadTrip.Gameplay
{
    // Plays looped music and fades between tracks. One sits in each scene with that scene's cue; the first one
    // survives scene changes and later ones only hand it their cue, so Restart does not cut the music.
    // Fades use unscaled time and the sources ignore AudioListener.pause: music stays on, quieter, while paused.
    public class MusicPlayer : MonoBehaviour
    {
        public static MusicPlayer Instance { get; private set; }

        [SerializeField] private MusicLibrary library;
        [SerializeField] private MusicCue sceneCue;

        private AudioSource current;
        private AudioSource previous;
        private MusicCue cue;
        private bool stopped = true;
        private float fadeOut = 0.5f;

        public AudioClip CurrentClip => stopped ? null : current.clip;

        private void Awake()
        {
            if (Instance != null)
            {
                Instance.Play(sceneCue);
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            current = CreateSource();
            previous = CreateSource();
            GameSettings.Changed += ApplySettings;
            ApplySettings();
            Play(sceneCue);
        }

        private void OnDestroy()
        {
            if (Instance != this) return;
            Instance = null;
            GameSettings.Changed -= ApplySettings;
        }

        public void Play(MusicCue next)
        {
            if (library == null) return;
            cue = next;
            AudioClip clip = library.ClipFor(next);
            if (!stopped && current.clip == clip) return;

            (current, previous) = (previous, current);
            fadeOut = library.changeFade;
            stopped = clip == null;
            current.Stop();
            current.clip = clip;
            current.volume = 0f;
            if (!stopped) current.Play();
        }

        // Quick fade to silence (crash). The next Play starts its track from the beginning.
        public void StopMusic()
        {
            stopped = true;
            fadeOut = library != null ? library.crashFade : 0.25f;
        }

        // Picks up a track changed in the library while playing (Music Picker).
        public void Refresh() => Play(cue);

        private void Update()
        {
            if (library == null) return;
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f); // a loading hitch must not skip the fade

            float target = 0f;
            float fade = fadeOut;
            if (!stopped)
            {
                target = library.LevelFor(cue) * library.GainOf(current.clip);
                fade = library.changeFade;
                if (AudioListener.pause)
                {
                    target *= library.pausedShare;
                    fade = library.pauseFade;
                }
            }
            Fade(current, target, dt / fade);
            Fade(previous, 0f, dt / fadeOut);
        }

        private static void Fade(AudioSource source, float target, float step)
        {
            source.volume = Mathf.MoveTowards(source.volume, target, step);
            if (target <= 0f && source.volume <= 0f && source.isPlaying) source.Stop();
        }

        private void ApplySettings() => current.mute = previous.mute = !GameSettings.Music;

        private AudioSource CreateSource()
        {
            AudioSource source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = true;
            source.ignoreListenerPause = true;
            source.priority = 0; // never the voice that gets dropped when many effects play
            return source;
        }
    }
}
