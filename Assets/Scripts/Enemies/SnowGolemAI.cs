using System.Collections;
using FrozenEscape.Core;
using UnityEngine;

namespace FrozenEscape.Enemies
{
    /// <summary>
    /// Level 4 Mini-Boss: Snow Golem with heavy Frost Slam AOE, Ice Boulder throws, and stun windows.
    /// </summary>
    public class SnowGolemAI : EnemyBase
    {
        [Header("Snow Golem Abilities")]
        [SerializeField] private float slamRadius = 4.5f;
        [SerializeField] private float slamWindup = 0.85f;
        [SerializeField] private float slamCooldown = 5f;
        [SerializeField] private float boulderRange = 14f;
        [SerializeField] private float boulderCooldown = 4f;
        [SerializeField] private BossProjectile boulderPrefab;

        private float _slamTimer;
        private float _boulderTimer;
        private bool _performingSpecial;

        protected override void Awake()
        {
            isBoss = true;
            base.Awake();
        }

        protected override void Update()
        {
            if (_slamTimer > 0f) _slamTimer -= Time.deltaTime;
            if (_boulderTimer > 0f) _boulderTimer -= Time.deltaTime;
            base.Update();
        }

        protected override void TickChase()
        {
            if (_performingSpecial) return;

            if (_targetPlayer != null && IsTargetAlive(_targetPlayer))
            {
                float dist = Vector3.Distance(transform.position, _targetPlayer.position);
                if (dist <= slamRadius * 0.9f && _slamTimer <= 0f)
                {
                    StartCoroutine(FrostSlamRoutine());
                    return;
                }

                if (dist > slamRadius && dist <= boulderRange && _boulderTimer <= 0f)
                {
                    ThrowIceBoulder(_targetPlayer.position);
                    return;
                }
            }

            base.TickChase();
        }

        private IEnumerator FrostSlamRoutine()
        {
            _performingSpecial = true;
            _slamTimer = slamCooldown;
            StopMovement();

            if (animator != null) animator.SetTrigger(GameConstants.AnimatorParams.AttackTrigger);

            // Telegraph ring on ground
            GameObject telegraph = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            telegraph.transform.position = transform.position + Vector3.up * 0.05f;
            telegraph.transform.localScale = new Vector3(slamRadius * 2f, 0.02f, slamRadius * 2f);
            Collider tCol = telegraph.GetComponent<Collider>();
            if (tCol != null) Destroy(tCol);
            Renderer tRend = telegraph.GetComponent<Renderer>();
            if (tRend != null) tRend.material.color = new Color(0.35f, 0.8f, 1f, 0.4f);

            yield return new WaitForSeconds(slamWindup);
            Destroy(telegraph);

            if (IsAlive)
            {
                AudioManager.Instance?.PlaySFX(enemyData != null ? enemyData.AttackSFX : null, 1f);
                Collider[] hits = Physics.OverlapSphere(transform.position, slamRadius);
                float dmg = enemyData != null ? enemyData.AttackDamage * 1.4f : 24f;

                foreach (Collider col in hits)
                {
                    IDamageable target = col.GetComponentInParent<IDamageable>();
                    if (target != null && target.IsAlive && target.Team != TeamId.Enemy)
                    {
                        Vector3 kb = (col.transform.position - transform.position);
                        kb.y = 0f;
                        kb = (kb.sqrMagnitude > 0.01f ? kb.normalized : transform.forward) * 10f;
                        target.TakeDamage(new DamageInfo(dmg, TeamId.Enemy, gameObject, col.transform.position, kb, 2f, 0.55f));
                    }
                }
            }

            // Short recovery window
            yield return new WaitForSeconds(0.6f);
            _performingSpecial = false;
        }

        private void ThrowIceBoulder(Vector3 targetPos)
        {
            _boulderTimer = boulderCooldown;
            FacePosition(targetPos);
            if (animator != null) animator.SetTrigger(GameConstants.AnimatorParams.ThrowTrigger);

            Vector3 origin = transform.position + transform.forward * 1.1f + Vector3.up * 2.1f;
            BossProjectile proj = boulderPrefab != null
                ? Instantiate(boulderPrefab, origin, Quaternion.identity)
                : BossProjectile.CreateRuntimeFallback(origin, new Color(0.55f, 0.85f, 1f, 1f));

            float dmg = enemyData != null ? enemyData.AttackDamage : 18f;
            proj.Launch(targetPos, dmg, 2.8f, gameObject, 1.5f);
        }
    }
}
