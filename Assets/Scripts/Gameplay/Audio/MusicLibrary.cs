using System;
using UnityEngine;

namespace TinyRoadTrip.Gameplay
{
    public enum MusicCue { Menu, Run }

    // Which track plays where, and how loud. Tracks are picked in Tools > Tiny Road Trip > Music Picker.
    [CreateAssetMenu(menuName = "Tiny Road Trip/Music Library")]
    public class MusicLibrary : ScriptableObject
    {
        [Serializable]
        public class Track
        {
            public AudioClip clip;
            [Tooltip("Evens out loudness between tracks (measured), so switching tracks does not change the mix.")]
            [Range(0f, 1f)] public float gain = 1f;
        }

        public AudioClip menuTrack;
        public AudioClip runTrack;

        [Header("Levels")]
        [Range(0f, 1f)] public float menuLevel = 0.8f;
        [Range(0f, 1f)] public float runLevel = 0.6f;
        [Tooltip("Share of the run level that stays audible on the pause screen.")]
        [Range(0f, 1f)] public float pausedShare = 0.35f;

        [Header("Fades (seconds)")]
        [Min(0.01f)] public float changeFade = 0.8f;
        [Min(0.01f)] public float pauseFade = 0.3f;
        [Min(0.01f)] public float crashFade = 0.25f;

        [Header("Choices")]
        public Track[] tracks = Array.Empty<Track>();

        public AudioClip ClipFor(MusicCue cue) => cue == MusicCue.Menu ? menuTrack : runTrack;

        public float LevelFor(MusicCue cue) => cue == MusicCue.Menu ? menuLevel : runLevel;

        public float GainOf(AudioClip clip)
        {
            foreach (Track track in tracks)
                if (track.clip == clip) return track.gain;
            return 1f;
        }
    }
}
