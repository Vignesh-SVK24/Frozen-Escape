using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FrozenEscape.UI
{
    /// <summary>
    /// Lightweight billboarded world-space bar for enemy health or P1/P2 overhead indicators.
    /// </summary>
    public class WorldHealthBar : MonoBehaviour
    {
        [SerializeField] private Slider healthSlider;
        [SerializeField] private TMP_Text labelText;
        [SerializeField] private Vector3 worldOffset = new Vector3(0f, 2.6f, 0f);
        [SerializeField] private bool hideWhenFull = false;

        private Transform _followTarget;
        private UnityEngine.Camera _mainCam;

        public void Initialize(Transform target, string label, Color barColor, Vector3 offset, bool autoHideWhenFull = false)
        {
            _followTarget = target;
            worldOffset = offset;
            hideWhenFull = autoHideWhenFull;

            if (labelText != null) labelText.text = label;
            if (healthSlider != null && healthSlider.fillRect != null)
            {
                Image fillImg = healthSlider.fillRect.GetComponent<Image>();
                if (fillImg != null) fillImg.color = barColor;
                healthSlider.value = 1f;
            }
        }

        public void SetHealth(float current, float max)
        {
            float normalized = max > 0f ? Mathf.Clamp01(current / max) : 0f;
            if (healthSlider != null)
            {
                healthSlider.value = normalized;
                healthSlider.gameObject.SetActive(!hideWhenFull || normalized < 0.999f);
            }
        }

        private void LateUpdate()
        {
            if (_followTarget != null)
            {
                transform.position = _followTarget.position + worldOffset;
            }

            if (_mainCam == null) _mainCam = UnityEngine.Camera.main;
            if (_mainCam != null)
            {
                transform.rotation = Quaternion.LookRotation(transform.position - _mainCam.transform.position);
            }
        }
    }
}
