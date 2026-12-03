using FrozenEscape.Core;
using FrozenEscape.Player;
using UnityEngine;

namespace FrozenEscape.Enemies
{
    /// <summary>
    /// Stealth detection component with a configurable vision cone, hearing radius, and suspicion meter.
    /// </summary>
    public class EnemyVision : MonoBehaviour
    {
        [Header("Detection Settings")]
        [SerializeField] private float visionRange = 12f;
        [Range(10f, 180f)]
        [SerializeField] private float visionAngle = 75f;
        [SerializeField] private float hearingRadius = 4f;
        [SerializeField] private float suspicionFillRate = 1.2f;
        [SerializeField] private float suspicionDecayRate = 0.45f;
        [SerializeField] private LayerMask occlusionMask = ~0;
        [SerializeField] private float eyeHeight = 1.2f;

        public float SuspicionLevel { get; private set; } // 0..1
        public Transform DetectedTarget { get; private set; }
        public Vector3 LastKnownPosition { get; private set; }
        public bool HasLineOfSight { get; private set; }

        public void Configure(float range, float angle, float hearing, float fillRate, float decayRate)
        {
            visionRange = range;
            visionAngle = angle;
            hearingRadius = hearing;
            suspicionFillRate = fillRate;
            suspicionDecayRate = decayRate;
        }

        public void TickVision(float deltaTime)
        {
            Transform bestTarget = null;
            float closestDist = float.MaxValue;
            HasLineOfSight = false;

            if (LevelManager.Instance != null)
            {
                foreach (PlayerController p in LevelManager.Instance.Players)
                {
                    if (p == null || !p.gameObject.activeInHierarchy) continue;
                    PlayerCombat combat = p.GetComponent<PlayerCombat>();
                    if (combat != null && !combat.IsAlive) continue;

                    float dist = Vector3.Distance(transform.position, p.transform.position);
                    if (CanSensePlayer(p.transform, dist))
                    {
                        if (dist < closestDist)
                        {
                            closestDist = dist;
                            bestTarget = p.transform;
                            HasLineOfSight = true;
                        }
                    }
                }
            }

            if (bestTarget != null)
            {
                DetectedTarget = bestTarget;
                LastKnownPosition = bestTarget.position;
                float distanceFactor = Mathf.Lerp(1.6f, 0.8f, Mathf.Clamp01(closestDist / visionRange));
                SuspicionLevel = Mathf.Clamp01(SuspicionLevel + suspicionFillRate * distanceFactor * deltaTime);
            }
            else
            {
                SuspicionLevel = Mathf.Clamp01(SuspicionLevel - suspicionDecayRate * deltaTime);
                if (SuspicionLevel <= 0.01f)
                {
                    DetectedTarget = null;
                }
            }
        }

        public void ForceAlert(Transform target)
        {
            if (target == null) return;
            DetectedTarget = target;
            LastKnownPosition = target.position;
            SuspicionLevel = 1f;
            HasLineOfSight = true;
        }

        private bool CanSensePlayer(Transform target, float distance)
        {
            if (distance <= hearingRadius)
            {
                return true;
            }

            if (distance > visionRange)
            {
                return false;
            }

            Vector3 eyePos = transform.position + Vector3.up * eyeHeight;
            Vector3 targetPos = target.position + Vector3.up * 1.0f;
            Vector3 dir = (targetPos - eyePos).normalized;

            Vector3 flatForward = transform.forward;
            flatForward.y = 0f;
            Vector3 flatDir = dir;
            flatDir.y = 0f;

            if (flatDir.sqrMagnitude > 0.001f && Vector3.Angle(flatForward, flatDir) > visionAngle * 0.5f)
            {
                return false;
            }

            if (Physics.Raycast(eyePos, dir, out RaycastHit hit, distance, occlusionMask, QueryTriggerInteraction.Ignore))
            {
                return hit.transform == target || hit.transform.IsChildOf(target);
            }

            return true;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.85f, 0.2f, 0.35f);
            Gizmos.DrawWireSphere(transform.position, hearingRadius);

            Vector3 eyePos = transform.position + Vector3.up * eyeHeight;
            Vector3 leftRay = Quaternion.Euler(0f, -visionAngle * 0.5f, 0f) * transform.forward * visionRange;
            Vector3 rightRay = Quaternion.Euler(0f, visionAngle * 0.5f, 0f) * transform.forward * visionRange;

            Gizmos.color = SuspicionLevel > 0.5f ? Color.red : Color.cyan;
            Gizmos.DrawLine(eyePos, eyePos + leftRay);
            Gizmos.DrawLine(eyePos, eyePos + rightRay);
            Gizmos.DrawWireSphere(transform.position, visionRange);
        }
    }
}
