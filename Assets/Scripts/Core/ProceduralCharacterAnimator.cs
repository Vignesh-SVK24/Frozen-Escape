using FrozenEscape.Core;
using UnityEngine;

namespace FrozenEscape.Core
{
    /// <summary>
    /// Provides expressive procedural movement bobbing, weapon swing arcs, and hit flash feedback
    /// on stylized multi-part 3D models when no skeletal RuntimeAnimatorController is assigned.
    /// Automatically yields if a full skeletal AnimatorController is attached.
    /// </summary>
    public class ProceduralCharacterAnimator : MonoBehaviour
    {
        [Header("Rig References")]
        [SerializeField] private Transform visualRoot;
        [SerializeField] private Transform weaponPivot;
        [SerializeField] private Animator skeletalAnimator;

        [Header("Motion Settings")]
        [SerializeField] private float walkBobAmplitude = 0.08f;
        [SerializeField] private float walkBobFrequency = 11f;
        [SerializeField] private float tiltAngle = 7f;
        [SerializeField] private float swingDuration = 0.24f;

        private Vector3 _baseLocalPos;
        private Quaternion _baseWeaponRot;
        private Vector3 _prevWorldPos;
        private float _swingTimer;
        private float _hitFlashTimer;
        private Renderer[] _renderers;
        private Color[] _originalColors;

        private bool HasSkeletalController =>
            skeletalAnimator != null && skeletalAnimator.runtimeAnimatorController != null;

        private void Awake()
        {
            if (visualRoot == null) visualRoot = transform;
            _baseLocalPos = visualRoot.localPosition;
            if (weaponPivot != null) _baseWeaponRot = weaponPivot.localRotation;
            _prevWorldPos = transform.position;

            _renderers = visualRoot.GetComponentsInChildren<Renderer>(true);
            _originalColors = new Color[_renderers.Length];
            for (int i = 0; i < _renderers.Length; i++)
            {
                if (_renderers[i] != null && _renderers[i].sharedMaterial != null && _renderers[i].sharedMaterial.HasProperty("_BaseColor"))
                {
                    _originalColors[i] = _renderers[i].sharedMaterial.GetColor("_BaseColor");
                }
                else if (_renderers[i] != null && _renderers[i].sharedMaterial != null)
                {
                    _originalColors[i] = _renderers[i].sharedMaterial.color;
                }
            }
        }

        private void Update()
        {
            float speed = (transform.position - _prevWorldPos).magnitude / Mathf.Max(0.0001f, Time.deltaTime);
            _prevWorldPos = transform.position;

            if (_hitFlashTimer > 0f)
            {
                _hitFlashTimer -= Time.deltaTime;
                if (_hitFlashTimer <= 0f) RestoreColors();
            }

            if (HasSkeletalController) return;

            if (speed > 0.35f)
            {
                float phase = Time.time * walkBobFrequency;
                float bob = Mathf.Abs(Mathf.Sin(phase)) * walkBobAmplitude;
                float sway = Mathf.Sin(phase) * tiltAngle;
                visualRoot.localPosition = _baseLocalPos + Vector3.up * bob;
                visualRoot.localRotation = Quaternion.Euler(4f, 0f, sway);
            }
            else
            {
                float idleBreath = Mathf.Sin(Time.time * 2.5f) * 0.02f;
                visualRoot.localPosition = Vector3.Lerp(visualRoot.localPosition, _baseLocalPos + Vector3.up * idleBreath, 10f * Time.deltaTime);
                visualRoot.localRotation = Quaternion.Slerp(visualRoot.localRotation, Quaternion.identity, 10f * Time.deltaTime);
            }

            if (weaponPivot != null && _swingTimer > 0f)
            {
                _swingTimer -= Time.deltaTime;
                float progress = 1f - Mathf.Clamp01(_swingTimer / Mathf.Max(0.01f, swingDuration));
                float swingYaw = Mathf.Lerp(-75f, 85f, Mathf.Sin(progress * Mathf.PI));
                weaponPivot.localRotation = _baseWeaponRot * Quaternion.Euler(35f, swingYaw, 0f);
                if (_swingTimer <= 0f) weaponPivot.localRotation = _baseWeaponRot;
            }
        }

        public void TriggerAttackSwing()
        {
            _swingTimer = swingDuration;
        }

        public void TriggerHitFlash(Color flashColor, float duration = 0.14f)
        {
            _hitFlashTimer = duration;
            for (int i = 0; i < _renderers.Length; i++)
            {
                if (_renderers[i] != null)
                {
                    _renderers[i].material.color = flashColor;
                }
            }
        }

        private void RestoreColors()
        {
            for (int i = 0; i < _renderers.Length; i++)
            {
                if (_renderers[i] != null)
                {
                    _renderers[i].material.color = _originalColors[i];
                }
            }
        }
    }
}
