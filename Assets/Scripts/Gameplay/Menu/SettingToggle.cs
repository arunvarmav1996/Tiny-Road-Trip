using UnityEngine;
using UnityEngine.UI;

namespace TinyRoadTrip.Gameplay
{
    // One on/off switch on the Settings board.
    public class SettingToggle : MonoBehaviour
    {
        public enum Setting { Music, Effects, Vibration }

        [SerializeField] private Setting setting;
        [SerializeField] private Image image;
        [SerializeField] private Sprite onSprite;
        [SerializeField] private Sprite offSprite;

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
            bool on = !IsOn;
            // Asking for music or effects while everything is muted means "let me hear it".
            if (on && setting != Setting.Vibration && GameSettings.Muted) GameSettings.Muted = false;

            switch (setting)
            {
                case Setting.Music: GameSettings.Music = on; break;
                case Setting.Effects: GameSettings.Effects = on; break;
                case Setting.Vibration:
                    GameSettings.Vibration = on;
                    GameSettings.Vibrate(); // a sample of what was switched on
                    break;
            }
        }

        // Sound switches show off while the sound stone mutes the game.
        private bool IsOn
        {
            get
            {
                switch (setting)
                {
                    case Setting.Music: return GameSettings.Music && !GameSettings.Muted;
                    case Setting.Effects: return GameSettings.Effects && !GameSettings.Muted;
                    default: return GameSettings.Vibration;
                }
            }
        }

        private void Refresh()
        {
            if (image != null) image.sprite = IsOn ? onSprite : offSprite;
        }
    }
}
