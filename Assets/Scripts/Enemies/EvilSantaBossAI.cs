using System.Collections;
using FrozenEscape.Core;
using UnityEngine;

namespace FrozenEscape.Enemies
{
    /// <summary>
    /// Level 5 Final Boss: Evil Santa!
    /// Multi-phase boss with Candy-Cane Smash, Exploding Gift Bombs, Sleigh Charge, and Minion Summons.
    /// </summary>
    public class EvilSantaBossAI : EnemyBase
    {
        [Header("Boss Phases & Abilities")]
        [SerializeField] private float giftBombCooldown = 4.2f;
        [SerializeField] private float sleighChargeCooldown = 7f;
        [SerializeField] private float summonCooldown = 12f;
        [SerializeField] private float sleighChargeSpeed = 16f;
        [SerializeField] private float sleighChargeDuration = 0.85f;
        [SerializeField] private int maxActiveMinions = 4;

        [Header("Prefabs & VFX")]
        [SerializeField] private BossProjectile giftBombPrefab;
        [SerializeField] private EnemyBase snowPenguinPrefab;
        [SerializeField] private EnemyBase snowmanPrefab;
        [SerializeField] private Transform[] summonPoints;

        private int _currentPhase = 1;
        private float _giftBombTimer = 2f;
        private float _sleighChargeTimer = 4f;
        private float _summonTimer = 6f;
        private bool _busyInPattern;

        protected override void Awake()
        {
            isBoss = true;
            base.Awake();
        }

        protected override void Update()
        {
            if (!IsAlive) return;
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing) return;

            UpdatePhase();

            if (_giftBombTimer > 0f) _giftBombTimer -= Time.deltaTime;
            if (_sleighChargeTimer > 0f) _sleighChargeTimer -= Time.deltaTime;
            if (_summonTimer > 0f) _summonTimer -= Time.deltaTime;

            base.Update();
        }

        private void UpdatePhase()
        {
            float ratio = MaxHealth > 0f ? _currentHealth / MaxHealth : 0f;
            int targetPhase = ratio <= 0.35f ? 3 : (ratio <= 0.70f ? 2 : 1);

            if (targetPhase != _currentPhase)
            {
                _currentPhase = targetPhase;
                if (animator != null) animator.SetInteger(GameConstants.AnimatorParams.Phase, _currentPhase);
                AudioManager.Instance?.PlaySFX(ProceduralAudioBank.BossRoar, 0.95f, 0.04f);
                Environment.WinterVFXHelper.SpawnBurst(transform.position + Vector3.up * 1.2f, new Color(0.95f, 0.15f, 0.2f), 28, 7f, 0.8f);
                GameEvents.RaiseObjectiveUpdated($"Evil Santa entered Phase {_currentPhase}!");
            }
        }

        protected override void TickChase()
        {
            if (_busyInPattern) return;

            if (_targetPlayer != null && IsTargetAlive(_targetPlayer))
            {
                float dist = Vector3.Distance(transform.position, _targetPlayer.position);

                if (_currentPhase >= 2 && _sleighChargeTimer <= 0f && dist >= 4f && dist <= 16f)
                {
                    StartCoroutine(SleighChargeRoutine(_targetPlayer));
                    return;
                }

                if (_currentPhase >= 3 && _summonTimer <= 0f)
                {
                    SummonFestiveMinions();
                    return;
                }

                if (_giftBombTimer <= 0f && dist <= 18f)
                {
                    ThrowGiftBombCluster(_targetPlayer.position);
                    return;
                }
            }

            base.TickChase();
        }

        private void ThrowGiftBombCluster(Vector3 centerPos)
        {
            _giftBombTimer = _currentPhase == 3 ? giftBombCooldown * 0.65f : giftBombCooldown;
            FacePosition(centerPos);
            if (animator != null) animator.SetTrigger(GameConstants.AnimatorParams.ThrowTrigger);

            int count = _currentPhase >= 2 ? 3 : 1;
            float dmg = enemyData != null ? enemyData.AttackDamage : 20f;

            for (int i = 0; i < count; i++)
            {
                Vector3 offset = i == 0
                    ? Vector3.zero
                    : new Vector3(Random.Range(-3.5f, 3.5f), 0f, Random.Range(-3.5f, 3.5f));

                Vector3 origin = transform.position + transform.forward * 1.1f + Vector3.up * 1.8f;
                BossProjectile bomb = giftBombPrefab != null
                    ? Instantiate(giftBombPrefab, origin, Quaternion.identity)
                    : BossProjectile.CreateRuntimeFallback(origin, new Color(0.95f, 0.15f, 0.2f, 1f));

                bomb.Launch(centerPos + offset, dmg, 3.1f, gameObject, 1.2f);
            }
        }

        private IEnumerator SleighChargeRoutine(Transform target)
        {
            _busyInPattern = true;
            _sleighChargeTimer = sleighChargeCooldown;
            StopMovement();

            FacePosition(target.position);
            yield return new WaitForSeconds(0.55f); // Windup telegraph

            Vector3 dir = (target.position - transform.position);
            dir.y = 0f;
            dir = dir.sqrMagnitude > 0.01f ? dir.normalized : transform.forward;

            float elapsed = 0f;
            float dmg = enemyData != null ? enemyData.AttackDamage * 1.35f : 26f;
            bool hitAny = false;

            while (elapsed < sleighChargeDuration && IsAlive)
            {
                transform.position += dir * (sleighChargeSpeed * _frostSlowMultiplier * Time.deltaTime);

                if (!hitAny)
                {
                    Collider[] hits = Physics.OverlapSphere(transform.position, 2.0f);
                    foreach (Collider col in hits)
                    {
                        IDamageable dmgTarget = col.GetComponentInParent<IDamageable>();
                        if (dmgTarget != null && dmgTarget.IsAlive && dmgTarget.Team != TeamId.Enemy)
                        {
                            dmgTarget.TakeDamage(new DamageInfo(dmg, TeamId.Enemy, gameObject, col.transform.position, dir * 11f));
                            hitAny = true;
                        }
                    }
                }

                elapsed += Time.deltaTime;
                yield return null;
            }

            yield return new WaitForSeconds(0.45f);
            _busyInPattern = false;
        }

        private void SummonFestiveMinions()
        {
            _summonTimer = summonCooldown;

            EnemyBase[] existing = FindObjectsByType<EnemyBase>();
            int minionCount = 0;
            foreach (EnemyBase e in existing)
            {
                if (e != null && e != this && e.IsAlive) minionCount++;
            }

            if (minionCount >= maxActiveMinions) return;

            for (int i = 0; i < 2; i++)
            {
                Vector3 pos = (summonPoints != null && summonPoints.Length > 0)
                    ? summonPoints[i % summonPoints.Length].position
                    : transform.position + (i == 0 ? transform.right : -transform.right) * 3.5f;

                EnemyBase prefab = (i % 2 == 0) ? snowPenguinPrefab : snowmanPrefab;
                if (prefab != null)
                {
                    Instantiate(prefab, pos, Quaternion.identity);
                }
            }
        }
    }
}
