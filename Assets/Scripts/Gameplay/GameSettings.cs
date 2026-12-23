using System;
using UnityEngine;

namespace TinyRoadTrip.Gameplay
{
    // Player preferences shared by every scene: mute, music, sound effects, vibration.
    // Saved in PlayerPrefs; anything that depends on them listens to Changed.
    public static class GameSettings
    {
        private const string MusicKey = "TinyRoadTrip.Music";
        private const string EffectsKey = "TinyRoadTrip.Effects";
        private const string VibrationKey = "TinyRoadTrip.Vibration";

        public static event Action Changed;

        // Master mute (the sound stone). Applied through AudioListener.volume by VolumeToggle.
        public static bool Muted
        {
            get => PlayerPrefs.GetInt(VolumeToggle.MutedKey, 0) == 1;
            set => Save(VolumeToggle.MutedKey, value);
        }

        public static bool Music
        {
            get => PlayerPrefs.GetInt(MusicKey, 1) == 1;
            set => Save(MusicKey, value);
        }

        public static bool Effects
        {
            get => PlayerPrefs.GetInt(EffectsKey, 1) == 1;
            set => Save(EffectsKey, value);
        }

        public static bool Vibration
        {
            get => PlayerPrefs.GetInt(VibrationKey, 1) == 1;
            set => Save(VibrationKey, value);
        }

        public static void Vibrate()
        {
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
            if (Vibration) Handheld.Vibrate();
#endif
        }

        private static void Save(string key, bool value)
        {
            PlayerPrefs.SetInt(key, value ? 1 : 0);
            PlayerPrefs.Save();
            Changed?.Invoke();
        }

        // Keeps a subscriber from the last play session out when domain reload is disabled.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetEvents() => Changed = null;
    }
}
