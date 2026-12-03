using FrozenEscape.Core;
using FrozenEscape.Player;
using UnityEngine;

namespace FrozenEscape.Enemies
{
    /// <summary>
    /// Level 3 Enemy: Dangerous Snowman patrol guard with vision cone, ranged icy snowballs, and melee slap.
    /// </summary>
    public class SnowmanAI : EnemyBase
    {
        [Header("Snowman Ranged Combat")]
        [SerializeField] private SnowballProjectile snowballPrefab;
        [SerializeField] private Transform throwPoint;
        [SerializeField] private float rangedThrowRange = 11f;
        [SerializeField] private float snowballSpeed = 16f;
        [SerializeField] private float meleeSlapRange = 2.1f;

        protected override void TickChase()
        {
            if (_targetPlayer == null || !IsTargetAlive(_targetPlayer))
            {
                base.TickChase();
                return;
            }

            float dist = Vector3.Distance(transform.position, _targetPlayer.position);
            if (dist <= rangedThrowRange && (vision == null || vision.HasLineOfSight))
            {
                CurrentState = EnemyState.Attack;
                StopMovement();
                UpdateAnimator(0f);
                return;
            }

            base.TickChase();
        }

        protected override void TickAttack()
        {
            if (_targetPlayer == null || !IsTargetAlive(_targetPlayer))
            {
                CurrentState = EnemyState.Patrol;
                return;
            }

            float dist = Vector3.Distance(transform.position, _targetPlayer.position);
            FacePosition(_targetPlayer.position);

            if (dist > rangedThrowRange * 1.2f)
            {
                CurrentState = EnemyState.Chase;
                return;
            }

            if (_attackCooldownTimer <= 0f)
            {
                if (dist <= meleeSlapRange)
                {
                    base.PerformAttack(_targetPlayer);
                }
                else
                {
                    ThrowIceSnowball(_targetPlayer);
                }

                _attackCooldownTimer = enemyData != null ? enemyData.AttackCooldown : 1.5f;
            }
        }

        private void ThrowIceSnowball(Transform target)
        {
            if (animator != null) animator.SetTrigger(GameConstants.AnimatorParams.ThrowTrigger);
            _procAnim?.TriggerAttackSwing();
            AudioClip atkClip = (enemyData != null && enemyData.AttackSFX != null) ? enemyData.AttackSFX : ProceduralAudioBank.Throw;
            AudioManager.Instance?.PlaySFX(atkClip, 0.75f);

            Vector3 origin = throwPoint != null
                ? throwPoint.position
                : transform.position + transform.forward * 0.9f + Vector3.up * 1.4f;

            Vector3 dir = (target.position + Vector3.up * 0.9f - origin).normalized;
            float dmg = enemyData != null ? enemyData.AttackDamage : 12f;

            SnowballProjectile proj = SnowballPool.Instance != null
                ? SnowballPool.Instance.Spawn(origin, Quaternion.LookRotation(dir))
                : (snowballPrefab != null
                    ? Instantiate(snowballPrefab, origin, Quaternion.LookRotation(dir))
                    : SnowballProjectile.CreateRuntimeFallback(origin, Quaternion.LookRotation(dir)));

            proj.Launch(dir, snowballSpeed, dmg, TeamId.Enemy, gameObject, 1.5f, 0.65f);
        }
    }
}
