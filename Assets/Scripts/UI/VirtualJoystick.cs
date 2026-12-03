using UnityEngine;
using UnityEngine.EventSystems;

namespace FrozenEscape.UI
{
    /// <summary>
    /// Touch-friendly virtual joystick for mobile and tablet play.
    /// </summary>
    public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private RectTransform background;
        [SerializeField] private RectTransform handle;
        [SerializeField] private float handleRange = 65f;

        public Vector2 Direction { get; private set; }

        public void OnPointerDown(PointerEventData eventData)
        {
            OnDrag(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (background == null) return;

            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                background, eventData.position, eventData.pressEventCamera, out Vector2 localPoint))
            {
                Vector2 normalized = localPoint / handleRange;
                Direction = normalized.magnitude > 1f ? normalized.normalized : normalized;

                if (handle != null)
                {
                    handle.anchoredPosition = Direction * handleRange;
                }
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            Direction = Vector2.zero;
            if (handle != null)
            {
                handle.anchoredPosition = Vector2.zero;
            }
        }
    }
}
