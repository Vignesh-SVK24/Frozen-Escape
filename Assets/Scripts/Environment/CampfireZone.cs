using FrozenEscape.Player;
using UnityEngine;

namespace FrozenEscape.Environment
{
    /// <summary>
    /// Warmth safe zone (campfire / festive brazier) that restores player warmth and minor health.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class CampfireZone : MonoBehaviour
    {
        [SerializeField] private float warmthRestorePerSecond = 18f;
        [SerializeField] private float healthRestorePerSecond = 2f;
        [SerializeField] private Light fireLight;
        [SerializeField] private float flickerAmount = 0.35f;

        private float _baseLightIntensity;

        private void Awake()
        {
            Collider col = GetComponent<Collider>();
            col.isTrigger = true;
            if (fireLight != null) _baseLightIntensity = fireLight.intensity;
        }

        private void Update()
        {
            if (fireLight != null)
            {
                float noise = Mathf.PerlinNoise(Time.time * 6f, transform.position.x);
                fireLight.intensity = _baseLightIntensity + (noise - 0.5f) * flickerAmount * _baseLightIntensity;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            PlayerWarmth warmth = other.GetComponentInParent<PlayerWarmth>();
            if (warmth != null) warmth.EnterCampfire(warmthRestorePerSecond);
        }

        private void OnTriggerStay(Collider other)
        {
            if (healthRestorePerSecond <= 0f) return;
            PlayerCombat combat = other.GetComponentInParent<PlayerCombat>();
            if (combat != null && combat.IsAlive)
            {
                combat.Heal(healthRestorePerSecond * Time.deltaTime);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            PlayerWarmth warmth = other.GetComponentInParent<PlayerWarmth>();
            if (warmth != null) warmth.ExitCampfire();
        }
    }
}
