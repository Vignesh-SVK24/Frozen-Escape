using System.Collections;
using FrozenEscape.Core;
using UnityEngine;

namespace FrozenEscape.Enemies
{
    /// <summary>
    /// Level 2 Enemy: Fast Snow Penguin that swarms players and performs belly-slide dash attacks.
    /// </summary>
    public class SnowPenguinAI : EnemyBase
    {
        [Header("Belly Slide Attack")]
        [SerializeField] private float slideDashSpeed = 12f;
        [SerializeField] private float slideDuration = 0.45f;
        [SerializeField] private float slideTriggerMinDist = 3.2f;
        [SerializeField] private float slideTriggerMaxDist = 6.5f;
        [SerializeField] private float slideCooldown = 4f;

        [Header("Snowball Spit")]
        [SerializeField] private float snowballRange = 9f;
        [SerializeField] private float snowballCooldown = 3.2f;
        [SerializeField] private float snowballSpeed = 14f;

        private float _slideCooldownTimer;
        private float _snowballCooldownTimer;
        private bool _isSliding;

        protected override void TickChase()
        {
            if (_isSliding) return;

            if (_slideCooldownTimer > 0f) _slideCooldownTimer -= Time.deltaTime;
            if (_snowballCooldownTimer > 0f) _snowballCooldownTimer -= Time.deltaTime;

            if (_targetPlayer != null && IsTargetAlive(_targetPlayer))
            {
                float dist = Vector3.Distance(transform.position, _targetPlayer.position);
                if (_slideCooldownTimer <= 0f && dist >= slideTriggerMinDist && dist <= slideTriggerMaxDist)
                {
                    StartCoroutine(BellySlideRoutine(_targetPlayer));
                    return;
                }

                if (_snowballCooldownTimer <= 0f && dist > slideTriggerMaxDist && dist <= snowballRange)
                {
                    SpitSnowball(_targetPlayer);
                }
            }

            base.TickChase();
        }

        private void SpitSnowball(Transform target)
        {
            _snowballCooldownTimer = snowballCooldown;
            FacePosition(target.position);
            if (animator != null) animator.SetTrigger(GameConstants.AnimatorParams.ThrowTrigger);
            AudioManager.Instance?.PlaySFX(ProceduralAudioBank.Throw, 0.65f);

            Vector3 origin = transform.position + transform.forward * 0.7f + Vector3.up * 0.8f;
            Vector3 dir = (target.position + Vector3.up * 0.8f - origin).normalized;
            float dmg = enemyData != null ? enemyData.AttackDamage * 0.75f : 8f;

            Player.SnowballProjectile proj = SnowballPool.Instance != null
                ? SnowballPool.Instance.Spawn(origin, Quaternion.LookRotation(dir))
                : Player.SnowballProjectile.CreateRuntimeFallback(origin, Quaternion.LookRotation(dir));

            proj.Launch(dir, snowballSpeed, dmg, TeamId.Enemy, gameObject, 1.0f, 0.75f);
        }

        private IEnumerator BellySlideRoutine(Transform target)
        {
            if (target == null) yield break;

            _isSliding = true;
            _slideCooldownTimer = slideCooldown;
            StopMovement();

            Vector3 dir = (target.position - transform.position);
            dir.y = 0f;
            dir.Normalize();

            if (dir.sqrMagnitude > 0.01f)
            {
                transform.rotation = Quaternion.LookRotation(dir, Vector3.up);
            }

            float elapsed = 0f;
            bool hitDealt = false;
            float dmg = enemyData != null ? enemyData.AttackDamage * 1.25f : 15f;

            while (elapsed < slideDuration && IsAlive)
            {
                transform.position += dir * (slideDashSpeed * _frostSlowMultiplier * Time.deltaTime);

                if (!hitDealt && target != null && Vector3.Distance(transform.position, target.position) <= 1.5f)
                {
                    IDamageable dmgTarget = target.GetComponentInParent<IDamageable>();
                    if (dmgTarget != null && dmgTarget.IsAlive)
                    {
                        dmgTarget.TakeDamage(new DamageInfo(dmg, TeamId.Enemy, gameObject, target.position, dir * 7f));
                        hitDealt = true;
                    }
                }

                elapsed += Time.deltaTime;
                yield return null;
            }

            _isSliding = false;
        }
    }
}
