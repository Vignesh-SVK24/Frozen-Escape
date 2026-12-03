using System.Collections.Generic;
using FrozenEscape.Core;
using FrozenEscape.Player;
using UnityEngine;

namespace FrozenEscape.CameraSystem
{
    /// <summary>
    /// Smooth 3D third-person follow camera positioned behind and slightly above the characters.
    /// Dynamically frames both playable characters when alive, zooms smoothly as they separate,
    /// and avoids clipping into walls.
    /// </summary>
    public class ThirdPersonFollowCamera : MonoBehaviour
    {
        [Header("Targets")]
        [SerializeField] private List<Transform> targets = new List<Transform>();

        [Header("Framing & Offset")]
        [SerializeField] private Vector3 baseOffset = new Vector3(0f, 8.5f, -10.5f);
        [SerializeField] private Vector3 lookAtOffset = new Vector3(0f, 1.3f, 0f);
        [SerializeField] private float positionSmoothTime = 0.18f;
        [SerializeField] private float rotationSmoothSpeed = 8f;

        [Header("Two-Player Dynamic Zoom")]
        [SerializeField] private float minExtraZoom = 0f;
        [SerializeField] private float maxExtraZoom = 12f;
        [SerializeField] private float separationZoomFactor = 0.55f;

        [Header("Collision Avoidance")]
        [SerializeField] private LayerMask obstacleLayers = ~0;
        [SerializeField] private float collisionPadding = 0.4f;

        private Vector3 _velocity;
        private float _shakeTimer;
        private float _shakeMagnitude;

        private void Start()
        {
            if (targets.Count == 0 && LevelManager.Instance != null)
            {
                foreach (PlayerController p in LevelManager.Instance.Players)
                {
                    if (p != null) targets.Add(p.transform);
                }
            }

            if (targets.Count == 0)
            {
                PlayerController[] found = FindObjectsByType<PlayerController>();
                foreach (PlayerController p in found) targets.Add(p.transform);
            }
        }

        private void LateUpdate()
        {
            if (targets.Count == 0) return;

            Bounds groupBounds = CalculateTargetBounds(out int activeCount);
            if (activeCount == 0) return;

            Vector3 focusPoint = groupBounds.center + lookAtOffset;
            float separation = Mathf.Max(groupBounds.size.x, groupBounds.size.z);
            float extraZoom = Mathf.Clamp(separation * separationZoomFactor, minExtraZoom, maxExtraZoom);

            Vector3 dirNorm = baseOffset.normalized;
            Vector3 desiredOffset = dirNorm * (baseOffset.magnitude + extraZoom);
            Vector3 desiredPos = focusPoint + desiredOffset;

            // Avoid geometry occlusion between focus point and camera
            Vector3 rayDir = desiredPos - focusPoint;
            float rayDist = rayDir.magnitude;
            if (Physics.Raycast(focusPoint, rayDir.normalized, out RaycastHit hit, rayDist, obstacleLayers, QueryTriggerInteraction.Ignore))
            {
                if (!hit.collider.CompareTag(GameConstants.Tags.Player) && !hit.collider.CompareTag(GameConstants.Tags.Enemy))
                {
                    desiredPos = hit.point - rayDir.normalized * collisionPadding;
                }
            }

            if (_shakeTimer > 0f)
            {
                _shakeTimer -= Time.deltaTime;
                desiredPos += Random.insideUnitSphere * _shakeMagnitude;
            }

            transform.position = Vector3.SmoothDamp(transform.position, desiredPos, ref _velocity, positionSmoothTime);

            Quaternion targetRot = Quaternion.LookRotation(focusPoint - transform.position, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSmoothSpeed * Time.deltaTime);
        }

        private Bounds CalculateTargetBounds(out int activeCount)
        {
            activeCount = 0;
            Bounds bounds = new Bounds();

            foreach (Transform t in targets)
            {
                if (t == null || !t.gameObject.activeInHierarchy) continue;

                PlayerCombat combat = t.GetComponent<PlayerCombat>();
                if (combat != null && !combat.IsAlive) continue;

                if (activeCount == 0)
                {
                    bounds = new Bounds(t.position, Vector3.zero);
                }
                else
                {
                    bounds.Encapsulate(t.position);
                }
                activeCount++;
            }

            // Fallback to first target if both are down so camera stays steady
            if (activeCount == 0 && targets.Count > 0 && targets[0] != null)
            {
                bounds = new Bounds(targets[0].position, Vector3.zero);
                activeCount = 1;
            }

            return bounds;
        }

        public void TriggerShake(float duration, float magnitude)
        {
            _shakeTimer = Mathf.Max(_shakeTimer, duration);
            _shakeMagnitude = Mathf.Max(_shakeMagnitude, magnitude);
        }

        public void SetTargets(List<Transform> newTargets)
        {
            targets = newTargets ?? new List<Transform>();
        }
    }
}
