using UnityEngine;
using UnityEngine.EventSystems;

namespace TinyRoadTrip.Gameplay
{
    // Pushes a board or stone in while a finger is on it.
    public class PressSquash : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField, Range(0.7f, 1f)] private float pressedScale = 0.93f;
        [SerializeField, Min(1f)] private float speed = 18f;

        private float target = 1f;

        public void OnPointerDown(PointerEventData eventData) => target = pressedScale;
        public void OnPointerUp(PointerEventData eventData) => target = 1f;

        private void OnDisable()
        {
            target = 1f;
            transform.localScale = Vector3.one;
        }

        private void Update()
        {
            float s = Mathf.MoveTowards(transform.localScale.x, target, speed * 0.1f * Time.unscaledDeltaTime);
            transform.localScale = new Vector3(s, s, 1f);
        }
    }
}
