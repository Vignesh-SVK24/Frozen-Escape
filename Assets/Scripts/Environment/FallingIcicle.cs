using System.Collections;
using FrozenEscape.Core;
using FrozenEscape.Player;
using UnityEngine;

namespace FrozenEscape.Environment
{
    /// <summary>
    /// Environmental winter hazard: shakes with a ground warning circle when a player steps beneath,
    /// then drops and deals impact + frost slow damage before respawning or destroying.
    /// </summary>
    public class FallingIcicle : MonoBehaviour
    {
        [SerializeField] private float triggerRadius = 2.4f;
        [SerializeField] private float warningDuration = 0.9f;
        [SerializeField] private float fallSpeed = 18f;
        [SerializeField] private float impactDamage = 20f;
        [SerializeField] private float impactRadius = 2f;
        [SerializeField] private float respawnDelay = 8f;
        [SerializeField] private AudioClip crackSFX;
        [SerializeField] private AudioClip shatterSFX;

        private Vector3 _initialPosition;
        private bool _triggered;
        private bool _respawning;
        private GameObject _warningRing;

        private void Awake()
        {
            _initialPosition = transform.position;
        }

        private void Update()
        {
            if (_triggered || _respawning) return;
            if (LevelManager.Instance == null) return;

            foreach (PlayerController p in LevelManager.Instance.Players)
            {
                if (p == null) continue;
                Vector2 flatSelf = new Vector2(transform.position.x, transform.position.z);
                Vector2 flatPlayer = new Vector2(p.transform.position.x, p.transform.position.z);
                if (Vector2.Distance(flatSelf, flatPlayer) <= triggerRadius)
                {
                    StartCoroutine(FallSequence());
                    break;
                }
            }
        }

        private IEnumerator FallSequence()
        {
            _triggered = true;
            AudioManager.Instance?.PlaySFXAtPosition(crackSFX, transform.position, 0.75f);

            // Place ground warning ring below icicle
            if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit groundHit, 40f))
            {
                _warningRing = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                _warningRing.transform.position = groundHit.point + Vector3.up * 0.04f;
                _warningRing.transform.localScale = new Vector3(impactRadius * 2f, 0.02f, impactRadius * 2f);
                Collider wc = _warningRing.GetComponent<Collider>();
                if (wc != null) Destroy(wc);
                Renderer wr = _warningRing.GetComponent<Renderer>();
                if (wr != null) wr.material.color = new Color(0.25f, 0.85f, 1f, 0.5f);
            }

            float shakeTime = 0f;
            while (shakeTime < warningDuration)
            {
                transform.position = _initialPosition + Random.insideUnitSphere * 0.08f;
                shakeTime += Time.deltaTime;
                yield return null;
            }

            transform.position = _initialPosition;

            // Drop until hitting ground
            float targetY = _warningRing != null ? _warningRing.transform.position.y : _initialPosition.y - 6f;
            while (transform.position.y > targetY + 0.35f)
            {
                transform.position += Vector3.down * (fallSpeed * Time.deltaTime);
                yield return null;
            }

            // Impact damage
            Collider[] hits = Physics.OverlapSphere(transform.position, impactRadius);
            foreach (Collider col in hits)
            {
                IDamageable target = col.GetComponentInParent<IDamageable>();
                if (target != null && target.IsAlive)
                {
                    target.TakeDamage(new DamageInfo(impactDamage, TeamId.NeutralProp, gameObject, transform.position, Vector3.zero, 1.5f, 0.6f));
                }
            }

            AudioManager.Instance?.PlaySFXAtPosition(shatterSFX, transform.position, 0.85f);
            if (_warningRing != null) Destroy(_warningRing);

            SetVisualVisible(false);
            _respawning = true;
            yield return new WaitForSeconds(respawnDelay);

            transform.position = _initialPosition;
            SetVisualVisible(true);
            _triggered = false;
            _respawning = false;
        }

        private void SetVisualVisible(bool visible)
        {
            foreach (Renderer r in GetComponentsInChildren<Renderer>()) r.enabled = visible;
            foreach (Collider c in GetComponentsInChildren<Collider>()) c.enabled = visible;
        }

        private void OnDestroy()
        {
            if (_warningRing != null) Destroy(_warningRing);
        }
    }
}
