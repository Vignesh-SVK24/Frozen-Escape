using FrozenEscape.Core;
using UnityEngine;

namespace FrozenEscape.Environment
{
    /// <summary>
    /// Lightweight particle effect spawner for hit sparks, frost impacts, boss ground smashes,
    /// prop destruction bursts, and final victory fireworks.
    /// </summary>
    public class WinterVFXHelper : MonoBehaviour
    {
        public static WinterVFXHelper Instance { get; private set; }

        private void Awake()
        {
            Instance = this;
        }

        private void OnEnable()
        {
            GameEvents.OnDamageDealt += HandleDamageDealt;
            GameEvents.OnBossDefeated += HandleBossDefeated;
            GameEvents.OnLevelCompleted += HandleLevelCompleted;
        }

        private void OnDisable()
        {
            GameEvents.OnDamageDealt -= HandleDamageDealt;
            GameEvents.OnBossDefeated -= HandleBossDefeated;
            GameEvents.OnLevelCompleted -= HandleLevelCompleted;
        }

        private void HandleDamageDealt(Vector3 pos, float amount, bool isFrost)
        {
            Color c = isFrost ? new Color(0.55f, 0.92f, 1f, 0.95f) : new Color(1f, 0.78f, 0.35f, 0.95f);
            SpawnBurst(pos + Vector3.up * 0.8f, c, isFrost ? 14 : 10, 4.5f, 0.45f);
        }

        private void HandleBossDefeated()
        {
            SpawnFirework(transform.position + Vector3.up * 4f, new Color(1f, 0.3f, 0.35f));
            SpawnFirework(transform.position + new Vector3(4f, 5f, 2f), new Color(0.3f, 0.85f, 1f));
            SpawnFirework(transform.position + new Vector3(-4f, 5f, -2f), new Color(1f, 0.85f, 0.25f));
        }

        private void HandleLevelCompleted(int levelNumber, bool isFinalVictory)
        {
            if (isFinalVictory)
            {
                AudioManager.Instance?.PlaySFX(ProceduralAudioBank.Victory, 0.85f, 0f);
                HandleBossDefeated();
            }
        }

        public static void SpawnBurst(Vector3 position, Color color, int count = 16, float speed = 5f, float lifetime = 0.55f)
        {
            GameObject go = new GameObject("WinterBurstVFX");
            go.transform.position = position;

            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.duration = 0.2f;
            main.loop = false;
            main.startLifetime = lifetime;
            main.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.4f, speed);
            main.startSize = new ParticleSystem.MinMaxCurve(0.12f, 0.28f);
            main.startColor = color;
            main.gravityModifier = 0.6f;

            var emission = ps.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.3f;

            Destroy(go, lifetime + 0.4f);
        }

        public static void SpawnFirework(Vector3 position, Color color)
        {
            SpawnBurst(position, color, 40, 9f, 1.3f);
        }
    }
}
