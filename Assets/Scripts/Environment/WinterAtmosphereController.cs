using UnityEngine;

namespace FrozenEscape.Environment
{
    /// <summary>
    /// Controls winter snow theme animations, falling snowflake particle systems, and URP fog mood per level.
    /// Automatically builds a soft procedural snowfall/snowflake particle emitter if none is assigned.
    /// </summary>
    public class WinterAtmosphereController : MonoBehaviour
    {
        [Header("Snow & Snowflake Particles")]
        [SerializeField] private ParticleSystem snowfallParticles;
        [SerializeField] private ParticleSystem snowflakeSwirlParticles;
        [SerializeField] private float maxSnowEmissionRate = 180f;
        [SerializeField] private float maxSnowflakeRate = 35f;

        [Header("Follow Target")]
        [SerializeField] private Transform followTarget;

        private void Awake()
        {
            if (snowfallParticles == null)
            {
                snowfallParticles = CreateProceduralSnowSystem("ProceduralSnowfall", 0.14f, 120f, 3.8f);
            }

            if (snowflakeSwirlParticles == null)
            {
                snowflakeSwirlParticles = CreateProceduralSnowSystem("ProceduralSnowflakes", 0.32f, 25f, 1.8f);
            }
        }

        private void LateUpdate()
        {
            Transform target = followTarget != null ? followTarget : (UnityEngine.Camera.main != null ? UnityEngine.Camera.main.transform : null);
            if (target != null)
            {
                Vector3 pos = target.position;
                transform.position = new Vector3(pos.x, pos.y + 12f, pos.z);
            }
        }

        public void ApplyLevelAtmosphere(float snowIntensity, Color fogColor, float fogDensity)
        {
            float clamped = Mathf.Clamp01(snowIntensity);

            if (snowfallParticles != null)
            {
                var emission = snowfallParticles.emission;
                emission.rateOverTime = Mathf.Lerp(25f, maxSnowEmissionRate, clamped);
            }

            if (snowflakeSwirlParticles != null)
            {
                var emission = snowflakeSwirlParticles.emission;
                emission.rateOverTime = Mathf.Lerp(8f, maxSnowflakeRate, clamped);
            }

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = fogColor;
            RenderSettings.fogDensity = fogDensity;
        }

        private ParticleSystem CreateProceduralSnowSystem(string childName, float size, float rate, float fallSpeed)
        {
            GameObject go = new GameObject(childName);
            go.transform.SetParent(transform, false);

            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.loop = true;
            main.startLifetime = 6f;
            main.startSpeed = 0.5f;
            main.startSize = new ParticleSystem.MinMaxCurve(size * 0.6f, size * 1.4f);
            main.startColor = new Color(0.95f, 0.98f, 1f, 0.85f);
            main.maxParticles = 1000;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = ps.emission;
            emission.rateOverTime = rate;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(36f, 2f, 36f);

            var velocityOverLifetime = ps.velocityOverLifetime;
            velocityOverLifetime.enabled = true;
            velocityOverLifetime.space = ParticleSystemSimulationSpace.World;
            velocityOverLifetime.x = new ParticleSystem.MinMaxCurve(-1.2f, 1.2f);
            velocityOverLifetime.y = new ParticleSystem.MinMaxCurve(-fallSpeed, -fallSpeed * 0.65f);
            velocityOverLifetime.z = new ParticleSystem.MinMaxCurve(-0.8f, 0.8f);

            var rotationOverLifetime = ps.rotationOverLifetime;
            rotationOverLifetime.enabled = true;
            rotationOverLifetime.z = new ParticleSystem.MinMaxCurve(-90f * Mathf.Deg2Rad, 90f * Mathf.Deg2Rad);

            return ps;
        }
    }
}
