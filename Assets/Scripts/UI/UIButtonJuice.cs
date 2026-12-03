using UnityEngine;
using UnityEngine.EventSystems;

namespace FrozenEscape.UI
{
    /// <summary>
    /// Adds subtle, responsive hover and click scale feedback to UI buttons without GC allocations.
    /// </summary>
    public class UIButtonJuice : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private float hoverScale = 1.06f;
        [SerializeField] private float pressedScale = 0.94f;
        [SerializeField] private float lerpSpeed = 14f;

        private Vector3 _baseScale = Vector3.one;
        private Vector3 _targetScale = Vector3.one;

        private void Awake()
        {
            _baseScale = transform.localScale;
            _targetScale = _baseScale;
        }

        private void OnEnable()
        {
            _targetScale = _baseScale;
            transform.localScale = _baseScale;
        }

        private void Update()
        {
            if ((transform.localScale - _targetScale).sqrMagnitude > 0.0001f)
            {
                transform.localScale = Vector3.Lerp(transform.localScale, _targetScale, Time.unscaledDeltaTime * lerpSpeed);
            }
        }

        public void OnPointerEnter(PointerEventData eventData) => _targetScale = _baseScale * hoverScale;
        public void OnPointerExit(PointerEventData eventData) => _targetScale = _baseScale;
        public void OnPointerDown(PointerEventData eventData) => _targetScale = _baseScale * pressedScale;
        public void OnPointerUp(PointerEventData eventData) => _targetScale = _baseScale * hoverScale;
    }
}
