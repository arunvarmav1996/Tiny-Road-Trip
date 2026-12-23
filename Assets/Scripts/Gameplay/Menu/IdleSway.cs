using UnityEngine;

namespace TinyRoadTrip.Gameplay
{
    // Slow rocking and bobbing for menu art (boards in the wind, the car on its springs).
    // Unscaled time, so it also moves while the game is frozen.
    public class IdleSway : MonoBehaviour
    {
        [SerializeField] private float degrees = 0.8f;
        [SerializeField] private Vector2 travel = Vector2.zero;
        [SerializeField, Min(0.1f)] private float period = 3.6f;
        [SerializeField, Range(0f, 1f)] private float phase = 0f;

        private RectTransform rect;
        private Vector2 basePosition;
        private float baseAngle;

        private void Awake()
        {
            rect = (RectTransform)transform;
            basePosition = rect.anchoredPosition;
            baseAngle = rect.localEulerAngles.z;
        }

        private void OnDisable()
        {
            rect.anchoredPosition = basePosition;
            rect.localRotation = Quaternion.Euler(0f, 0f, baseAngle);
        }

        private void Update()
        {
            float t = (Time.unscaledTime / period + phase) * 2f * Mathf.PI;
            // A second, slower wave keeps the motion from looking like a metronome.
            float swing = Mathf.Sin(t) * 0.75f + Mathf.Sin(t * 0.43f + 1.3f) * 0.25f;
            rect.localRotation = Quaternion.Euler(0f, 0f, baseAngle + swing * degrees);
            rect.anchoredPosition = basePosition + travel * Mathf.Sin(t * 2f);
        }
    }
}
