using FrozenEscape.Player;
using UnityEngine;

namespace FrozenEscape.Environment
{
    /// <summary>
    /// Winter blizzard gust zone that pushes players in windDirection and increases cold drain.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class BlizzardWindZone : MonoBehaviour
    {
        [SerializeField] private Vector3 windDirection = new Vector3(1f, 0f, 0f);
        [SerializeField] private float windPushStrength = 3.2f;
        [SerializeField] private float extraColdDrainPerSecond = 4.5f;
        [SerializeField] private bool gustPeriodically = true;
        [SerializeField] private float gustCycleSeconds = 6f;

        private float _currentMultiplier = 1f;

        private void Awake()
        {
            GetComponent<Collider>().isTrigger = true;
        }

        private void Update()
        {
            if (gustPeriodically)
            {
                float wave = Mathf.Sin((Time.time / Mathf.Max(0.5f, gustCycleSeconds)) * Mathf.PI * 2f);
                _currentMultiplier = Mathf.Clamp01(wave * 0.5f + 0.5f);
            }
            else
            {
                _currentMultiplier = 1f;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            PlayerWarmth warmth = other.GetComponentInParent<PlayerWarmth>();
            warmth?.AddBlizzardDrain(extraColdDrainPerSecond);
        }

        private void OnTriggerStay(Collider other)
        {
            PlayerController player = other.GetComponentInParent<PlayerController>();
            if (player != null)
            {
                player.SetWindForce(windDirection.normalized * (windPushStrength * _currentMultiplier));
            }
        }

        private void OnTriggerExit(Collider other)
        {
            PlayerController player = other.GetComponentInParent<PlayerController>();
            player?.SetWindForce(Vector3.zero);

            PlayerWarmth warmth = other.GetComponentInParent<PlayerWarmth>();
            warmth?.RemoveBlizzardDrain(extraColdDrainPerSecond);
        }
    }
}
