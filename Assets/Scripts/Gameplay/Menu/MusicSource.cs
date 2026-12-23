using UnityEngine;

namespace TinyRoadTrip.Gameplay
{
    // Silences the AudioSource beside it while music is switched off (main menu theme).
    [RequireComponent(typeof(AudioSource))]
    public class MusicSource : MonoBehaviour
    {
        private AudioSource source;

        private void Awake()
        {
            source = GetComponent<AudioSource>();
            GameSettings.Changed += Apply;
            Apply();
        }

        private void OnDestroy() => GameSettings.Changed -= Apply;

        private void Apply() => source.mute = !GameSettings.Music;
    }
}
