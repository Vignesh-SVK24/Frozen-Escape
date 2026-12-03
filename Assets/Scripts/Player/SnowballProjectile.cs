using FrozenEscape.Core;
using FrozenEscape.Environment;
using UnityEngine;

namespace FrozenEscape.Player
{
    /// <summary>
    /// 3D snowball projectile used by players, snow penguins, and snowmen with slight arc,
    /// trail effect, object-pool recycling, impact burst, and frost slow.
    /// </summary>
    public class SnowballProjectile : MonoBehaviour
    {
        [SerializeField] private float lifetime = 3.5f;
        [SerializeField] private float gravityScale = 0.35f;
        [SerializeField] private float hitRadius = 0.35f;
        [SerializeField] private GameObject impactVFXPrefab;
        [SerializeField] private AudioClip impactSFX;
        [SerializeField] private TrailRenderer trail;

        private Vector3 _velocity;
        private float _damage;
        private TeamId _sourceTeam;
        private GameObject _instigator;
        private float _slowDuration;
        private float _slowMultiplier;
        private float _age;
        private bool _launched;
        private SnowballPool _poolOwner;

        public void SetPoolOwner(SnowballPool pool) => _poolOwner = pool;

        public void Launch(
            Vector3 direction,
            float speed,
            float damage,
            TeamId sourceTeam,
            GameObject instigator,
            float slowDuration = 1.5f,
            float slowMultiplier = 0.6f)
        {
            _velocity = direction.normalized * speed + Vector3.up * 1.4f;
            _damage = damage;
            _sourceTeam = sourceTeam;
            _instigator = instigator;
            _slowDuration = slowDuration;
            _slowMultiplier = slowMultiplier;
            _launched = true;
            _age = 0f;

            if (trail != null) trail.Clear();
        }

        private void Update()
        {
            if (!_launched) return;

            _age += Time.deltaTime;
            if (_age >= lifetime)
            {
                Despawn();
                return;
            }

            _velocity += Physics.gravity * (gravityScale * Time.deltaTime);
            Vector3 step = _velocity * Time.deltaTime;

            if (step.sqrMagnitude > 0.000001f &&
                Physics.SphereCast(transform.position, hitRadius, step.normalized, out RaycastHit hit, step.magnitude))
            {
                HandleImpact(hit.collider, hit.point);
                return;
            }

            transform.position += step;
        }

        private void HandleImpact(Collider col, Vector3 hitPoint)
        {
            if (_instigator != null && (col.gameObject == _instigator || col.transform.IsChildOf(_instigator.transform)))
            {
                return;
            }

            IDamageable target = col.GetComponentInParent<IDamageable>();
            if (target != null && target.IsAlive)
            {
                if (_sourceTeam == TeamId.CoopPlayers && target.Team == TeamId.CoopPlayers)
                {
                    return;
                }

                if (target.Team != _sourceTeam || target.Team == TeamId.NeutralProp)
                {
                    Vector3 kb = _velocity.normalized * 4f;
                    kb.y = 0f;
                    target.TakeDamage(new DamageInfo(_damage, _sourceTeam, _instigator, hitPoint, kb, _slowDuration, _slowMultiplier));
                }
            }

            if (impactVFXPrefab != null)
            {
                Instantiate(impactVFXPrefab, hitPoint, Quaternion.identity);
            }
            else
            {
                WinterVFXHelper.SpawnBurst(hitPoint, new Color(0.85f, 0.96f, 1f, 0.9f), 10, 4f, 0.38f);
            }

            AudioManager.Instance?.PlaySFXAtPosition(impactSFX != null ? impactSFX : ProceduralAudioBank.Hit, hitPoint, 0.55f);
            Despawn();
        }

        private void Despawn()
        {
            _launched = false;
            if (_poolOwner != null)
            {
                _poolOwner.Return(this);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public static SnowballProjectile CreateRuntimeFallback(Vector3 position, Quaternion rotation)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = "SnowballProjectile";
            go.transform.position = position;
            go.transform.rotation = rotation;
            go.transform.localScale = Vector3.one * 0.35f;

            Collider col = go.GetComponent<Collider>();
            if (col != null) Destroy(col);

            Renderer rend = go.GetComponent<Renderer>();
            if (rend != null)
            {
                rend.material.color = new Color(0.92f, 0.97f, 1f, 1f);
            }

            TrailRenderer tr = go.AddComponent<TrailRenderer>();
            tr.time = 0.22f;
            tr.startWidth = 0.24f;
            tr.endWidth = 0.02f;
            tr.startColor = new Color(0.8f, 0.95f, 1f, 0.75f);
            tr.endColor = new Color(0.8f, 0.95f, 1f, 0f);
            Shader s = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Sprites/Default");
            if (s != null) tr.material = new Material(s);

            SnowballProjectile sb = go.AddComponent<SnowballProjectile>();
            sb.trail = tr;
            return sb;
        }
    }
}
