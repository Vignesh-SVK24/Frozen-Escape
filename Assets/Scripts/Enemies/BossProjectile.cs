using FrozenEscape.Core;
using UnityEngine;

namespace FrozenEscape.Enemies
{
    /// <summary>
    /// Parabolic explosive projectile used by Snow Golem (ice boulder) and Evil Santa (exploding gift bomb).
    /// </summary>
    public class BossProjectile : MonoBehaviour
    {
        [SerializeField] private float explosionRadius = 3.2f;
        [SerializeField] private float flightDuration = 1.15f;
        [SerializeField] private float arcHeight = 4.5f;
        [SerializeField] private GameObject explosionVFXPrefab;
        [SerializeField] private AudioClip explosionSFX;

        private Vector3 _startPos;
        private Vector3 _targetPos;
        private float _damage;
        private float _slowDuration;
        private float _elapsed;
        private bool _launched;
        private GameObject _instigator;
        private GameObject _warningRing;

        public void Launch(Vector3 targetPosition, float damage, float radius, GameObject instigator, float slowDuration = 1.5f)
        {
            _startPos = transform.position;
            _targetPos = targetPosition;
            _damage = damage;
            explosionRadius = radius;
            _instigator = instigator;
            _slowDuration = slowDuration;
            _elapsed = 0f;
            _launched = true;

            CreateWarningRing(targetPosition, radius);
        }

        private void CreateWarningRing(Vector3 pos, float radius)
        {
            _warningRing = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            _warningRing.name = "BossProjectileWarning";
            _warningRing.transform.position = new Vector3(pos.x, pos.y + 0.05f, pos.z);
            _warningRing.transform.localScale = new Vector3(radius * 2f, 0.02f, radius * 2f);
            Collider col = _warningRing.GetComponent<Collider>();
            if (col != null) Destroy(col);

            Renderer rend = _warningRing.GetComponent<Renderer>();
            if (rend != null)
            {
                rend.material.color = new Color(1f, 0.2f, 0.2f, 0.45f);
            }
        }

        private void Update()
        {
            if (!_launched) return;

            _elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(_elapsed / flightDuration);

            Vector3 pos = Vector3.Lerp(_startPos, _targetPos, t);
            pos.y += Mathf.Sin(t * Mathf.PI) * arcHeight;
            transform.position = pos;
            transform.Rotate(Vector3.right, 240f * Time.deltaTime);

            if (t >= 1f)
            {
                Explode();
            }
        }

        private void Explode()
        {
            Collider[] hits = Physics.OverlapSphere(_targetPos, explosionRadius);
            foreach (Collider col in hits)
            {
                IDamageable target = col.GetComponentInParent<IDamageable>();
                if (target != null && target.IsAlive && target.Team != TeamId.Enemy)
                {
                    Vector3 kb = (col.transform.position - _targetPos);
                    kb.y = 0f;
                    kb = (kb.sqrMagnitude > 0.01f ? kb.normalized : Vector3.forward) * 9f;
                    target.TakeDamage(new DamageInfo(_damage, TeamId.Enemy, _instigator, _targetPos, kb, _slowDuration, 0.55f));
                }
            }

            if (explosionVFXPrefab != null)
            {
                Instantiate(explosionVFXPrefab, _targetPos, Quaternion.identity);
            }
            AudioManager.Instance?.PlaySFXAtPosition(explosionSFX, _targetPos, 0.9f);

            if (_warningRing != null) Destroy(_warningRing);
            Destroy(gameObject);
        }

        private void OnDestroy()
        {
            if (_warningRing != null) Destroy(_warningRing);
        }

        public static BossProjectile CreateRuntimeFallback(Vector3 origin, Color tint)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = "BossProjectile";
            go.transform.position = origin;
            go.transform.localScale = Vector3.one * 0.7f;
            Collider col = go.GetComponent<Collider>();
            if (col != null) Destroy(col);
            Renderer rend = go.GetComponent<Renderer>();
            if (rend != null) rend.material.color = tint;
            return go.AddComponent<BossProjectile>();
        }
    }
}
