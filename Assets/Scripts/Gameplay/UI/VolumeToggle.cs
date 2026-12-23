using UnityEngine;
using UnityEngine.UI;

namespace TinyRoadTrip.Gameplay
{
    // Sound stone (main menu and pause screen): tap to mute / unmute all game audio. The choice is saved and re-applied on
    // every launch. Uses AudioListener.volume, which is separate from AudioListener.pause (used by the pause menu).
    public class VolumeToggle : MonoBehaviour
    {
        public const string MutedKey = "TinyRoadTrip.Muted";

        [SerializeField] private Image icon;
        [Tooltip("Shown while muted (e.g. a slash across the speaker icon).")]
        [SerializeField] private GameObject mutedMark;
        [SerializeField, Range(0f, 1f)] private float mutedIconAlpha = 0.5f;
        [Tooltip("Optional: swap the whole picture instead of using the mark and the fade.")]
        [SerializeField] private Sprite onSprite;
        [SerializeField] private Sprite mutedSprite;

        public static bool IsMuted => GameSettings.Muted;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void ApplySavedSetting()
        {
            ApplyVolume();
            GameSettings.Changed -= ApplyVolume;
            GameSettings.Changed += ApplyVolume;
        }

        private static void ApplyVolume()
        {
            AudioListener.volume = IsMuted ? 0f : 1f;
        }

        private void OnEnable()
        {
            GameSettings.Changed += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            GameSettings.Changed -= Refresh;
        }

        public void Toggle()
        {
            GameSettings.Muted = !IsMuted;
        }

        private void Refresh()
        {
            bool muted = IsMuted;
            if (icon != null && onSprite != null && mutedSprite != null)
            {
                icon.sprite = muted ? mutedSprite : onSprite;
            }
            else if (icon != null)
            {
                Color c = icon.color;
                c.a = muted ? mutedIconAlpha : 1f;
                icon.color = c;
            }
            if (mutedMark != null) mutedMark.SetActive(muted);
        }
    }
}
