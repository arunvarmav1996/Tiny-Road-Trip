using UnityEngine;

namespace TinyRoadTrip.Gameplay
{
    // A board drops in from above with one small bounce whenever its panel opens.
    // Unscaled time: Pause and Game Over open while the game is frozen.
    public class PanelDrop : MonoBehaviour
    {
        [SerializeField] private float height = 260f;
        [SerializeField, Min(0.05f)] private float duration = 0.32f;

        private RectTransform rect;
        private Vector2 restPosition;
        private float elapsed;

        private void Awake()
        {
            rect = (RectTransform)transform;
            restPosition = rect.anchoredPosition;
        }

        private void OnEnable()
        {
            elapsed = 0f;
            Place(0f);
        }

        private void OnDisable() => rect.anchoredPosition = restPosition;

        private void Update()
        {
            if (elapsed >= duration) return;
            elapsed += Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            Place(Mathf.Clamp01(elapsed / duration));
        }

        private void Place(float t)
        {
            const float overshoot = 1.4f;
            float u = t - 1f;
            float eased = u * u * ((overshoot + 1f) * u + overshoot) + 1f;
            rect.anchoredPosition = restPosition + new Vector2(0f, height * (1f - eased));
        }
    }
}
