using System.Collections.Generic;
using FrozenEscape.Core;
using FrozenEscape.Data;
using FrozenEscape.Player;
using UnityEngine;
using UnityEngine.AI;

namespace FrozenEscape.Enemies
{
    /// <summary>
    /// Base enemy state machine (Patrol -> Suspicious -> Chase -> Attack -> Stunned -> Dead).
    /// Uses NavMeshAgent when baked on a NavMesh, or automatically falls back to direct ground steering
    /// so levels remain playable right away in prototypes.
    /// </summary>
    public class EnemyBase : MonoBehaviour, IDamageable
    {
        [Header("Data & Visuals")]
        [SerializeField] protected EnemyDataSO enemyData;
        [SerializeField] protected Animator animator;
        [SerializeField] protected EnemyVision vision;
        [SerializeField] protected bool isBoss;

        [Header("Patrol Route")]
        [SerializeField] protected List<Transform> patrolPoints = new List<Transform>();

        protected NavMeshAgent _agent;
        protected ProceduralCharacterAnimator _procAnim;
        protected UI.WorldHealthBar _worldHealthBar;
        protected float _currentHealth;
        protected float _attackCooldownTimer;
        protected float _patrolWaitTimer;
        protected float _stunTimer;
        protected float _frostSlowTimer;
        protected float _frostSlowMultiplier = 1f;
        protected int _patrolIndex;
        protected Transform _targetPlayer;
        protected Vector3 _spawnPosition;

        public EnemyDataSO Data => enemyData;
        public EnemyState CurrentState { get; protected set; } = EnemyState.Patrol;
        public TeamId Team => TeamId.Enemy;
        public bool IsAlive => _currentHealth > 0f && CurrentState != EnemyState.Dead;
        public float CurrentHealth => _currentHealth;
        public float MaxHealth => enemyData != null ? enemyData.MaxHealth : 60f;

        protected virtual void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
            _procAnim = GetComponent<ProceduralCharacterAnimator>();
            _worldHealthBar = GetComponentInChildren<UI.WorldHealthBar>(true);
            if (vision == null) vision = GetComponent<EnemyVision>();
            _spawnPosition = transform.position;
            _currentHealth = MaxHealth;

            if (enemyData != null && vision != null)
            {
                vision.Configure(
                    enemyData.VisionRange,
                    enemyData.VisionAngle,
                    enemyData.HearingRadius,
                    enemyData.SuspicionFillRate,
                    enemyData.SuspicionDecayRate);
            }
        }

        protected virtual void Start()
        {
            LevelManager.Instance?.RegisterEnemy(this);
            if (_worldHealthBar != null)
            {
                string label = enemyData != null ? enemyData.EnemyName : name;
                _worldHealthBar.Initialize(transform, label, new Color(0.92f, 0.22f, 0.28f), new Vector3(0f, 2.5f, 0f), !isBoss);
                _worldHealthBar.SetHealth(_currentHealth, MaxHealth);
            }
            if (isBoss && enemyData != null)
            {
                GameEvents.RaiseBossHealthChanged(enemyData.EnemyName, _currentHealth, MaxHealth);
            }
        }

        protected virtual void Update()
        {
            if (!IsAlive) return;
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing) return;

            if (_attackCooldownTimer > 0f) _attackCooldownTimer -= Time.deltaTime;
            if (_frostSlowTimer > 0f)
            {
                _frostSlowTimer -= Time.deltaTime;
                if (_frostSlowTimer <= 0f) _frostSlowMultiplier = 1f;
            }

            if (CurrentState == EnemyState.Stunned)
            {
                _stunTimer -= Time.deltaTime;
                if (_stunTimer <= 0f)
                {
                    CurrentState = _targetPlayer != null ? EnemyState.Chase : EnemyState.Patrol;
                }
                UpdateAnimator(0f);
                return;
            }

            if (vision != null)
            {
                vision.TickVision(Time.deltaTime);
                if (vision.SuspicionLevel >= 0.99f && vision.DetectedTarget != null)
                {
                    _targetPlayer = vision.DetectedTarget;
                    if (CurrentState == EnemyState.Patrol || CurrentState == EnemyState.Suspicious)
                    {
                        CurrentState = EnemyState.Chase;
                    }
                }
                else if (vision.SuspicionLevel >= 0.3f && CurrentState == EnemyState.Patrol)
                {
                    CurrentState = EnemyState.Suspicious;
                }
                else if (vision.SuspicionLevel <= 0.05f && CurrentState == EnemyState.Suspicious)
                {
                    CurrentState = EnemyState.Patrol;
                }
            }
            else
            {
                PlayerController nearest = LevelManager.Instance?.GetNearestAlivePlayer(transform.position);
                if (nearest != null)
                {
                    _targetPlayer = nearest.transform;
                    CurrentState = EnemyState.Chase;
                }
            }

            TickStateMachine();
        }

        protected virtual void TickStateMachine()
        {
            switch (CurrentState)
            {
                case EnemyState.Patrol:
                    TickPatrol();
                    break;
                case EnemyState.Suspicious:
                    TickSuspicious();
                    break;
                case EnemyState.Chase:
                    TickChase();
                    break;
                case EnemyState.Attack:
                    TickAttack();
                    break;
            }
        }

        protected virtual void TickPatrol()
        {
            float patrolSpeed = (enemyData != null ? enemyData.PatrolSpeed : 2.8f) * _frostSlowMultiplier;
            if (patrolPoints == null || patrolPoints.Count == 0)
            {
                UpdateAnimator(0f);
                return;
            }

            Transform wp = patrolPoints[_patrolIndex];
            if (wp == null) return;

            float dist = Vector3.Distance(transform.position, wp.position);
            if (dist <= 0.8f)
            {
                _patrolWaitTimer += Time.deltaTime;
                UpdateAnimator(0f);
                float wait = enemyData != null ? enemyData.PatrolWaitTime : 1.5f;
                if (_patrolWaitTimer >= wait)
                {
                    _patrolWaitTimer = 0f;
                    _patrolIndex = (_patrolIndex + 1) % patrolPoints.Count;
                }
            }
            else
            {
                MoveTowards(wp.position, patrolSpeed);
                UpdateAnimator(patrolSpeed);
            }
        }

        protected virtual void TickSuspicious()
        {
            float speed = (enemyData != null ? enemyData.PatrolSpeed : 2.8f) * _frostSlowMultiplier;
            if (vision != null)
            {
                MoveTowards(vision.LastKnownPosition, speed);
                UpdateAnimator(speed);
            }
        }

        protected virtual void TickChase()
        {
            if (_targetPlayer == null || !IsTargetAlive(_targetPlayer))
            {
                PlayerController fallback = LevelManager.Instance?.GetNearestAlivePlayer(transform.position);
                _targetPlayer = fallback != null ? fallback.transform : null;
                if (_targetPlayer == null)
                {
                    CurrentState = EnemyState.Patrol;
                    return;
                }
            }

            float chaseSpeed = (enemyData != null ? enemyData.ChaseSpeed : 5.2f) * _frostSlowMultiplier;
            float attackRange = enemyData != null ? enemyData.AttackRange : 2f;
            float dist = Vector3.Distance(transform.position, _targetPlayer.position);

            if (dist <= attackRange)
            {
                CurrentState = EnemyState.Attack;
                StopMovement();
                UpdateAnimator(0f);
            }
            else
            {
                MoveTowards(_targetPlayer.position, chaseSpeed);
                UpdateAnimator(chaseSpeed);
            }
        }

        protected virtual void TickAttack()
        {
            if (_targetPlayer == null || !IsTargetAlive(_targetPlayer))
            {
                CurrentState = EnemyState.Patrol;
                return;
            }

            float attackRange = enemyData != null ? enemyData.AttackRange : 2f;
            float dist = Vector3.Distance(transform.position, _targetPlayer.position);
            FacePosition(_targetPlayer.position);

            if (dist > attackRange * 1.25f)
            {
                CurrentState = EnemyState.Chase;
                return;
            }

            if (_attackCooldownTimer <= 0f)
            {
                PerformAttack(_targetPlayer);
                _attackCooldownTimer = enemyData != null ? enemyData.AttackCooldown : 1.3f;
            }
        }

        protected virtual void PerformAttack(Transform target)
        {
            if (animator != null) animator.SetTrigger(GameConstants.AnimatorParams.AttackTrigger);
            _procAnim?.TriggerAttackSwing();
            AudioClip atkClip = (enemyData != null && enemyData.AttackSFX != null) ? enemyData.AttackSFX : ProceduralAudioBank.Swing;
            AudioManager.Instance?.PlaySFX(atkClip, 0.8f);

            IDamageable dmgTarget = target.GetComponentInParent<IDamageable>();
            if (dmgTarget != null && dmgTarget.IsAlive)
            {
                float dmg = enemyData != null ? enemyData.AttackDamage : 12f;
                Vector3 dir = (target.position - transform.position).normalized;
                dir.y = 0f;
                dmgTarget.TakeDamage(new DamageInfo(dmg, TeamId.Enemy, gameObject, target.position, dir * 5f));
            }
        }

        protected void MoveTowards(Vector3 destination, float speed)
        {
            if (_agent != null && _agent.enabled && _agent.isOnNavMesh)
            {
                _agent.isStopped = false;
                _agent.speed = speed;
                _agent.SetDestination(destination);
                return;
            }

            Vector3 toDest = destination - transform.position;
            toDest.y = 0f;
            if (toDest.sqrMagnitude > 0.01f)
            {
                Vector3 dir = toDest.normalized;
                transform.position += dir * (speed * Time.deltaTime);
                FacePosition(destination);
            }
        }

        protected void StopMovement()
        {
            if (_agent != null && _agent.enabled && _agent.isOnNavMesh)
            {
                _agent.isStopped = true;
            }
        }

        protected void FacePosition(Vector3 worldPos)
        {
            Vector3 dir = worldPos - transform.position;
            dir.y = 0f;
            if (dir.sqrMagnitude > 0.001f)
            {
                Quaternion rot = Quaternion.LookRotation(dir.normalized, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, rot, 10f * Time.deltaTime);
            }
        }

        protected bool IsTargetAlive(Transform target)
        {
            IDamageable dmg = target.GetComponentInParent<IDamageable>();
            return dmg != null && dmg.IsAlive;
        }

        public virtual void TakeDamage(DamageInfo info)
        {
            if (!IsAlive) return;
            if (info.SourceTeam == TeamId.Enemy) return;

            _currentHealth = Mathf.Max(0f, _currentHealth - info.Amount);

            if (info.Instigator != null)
            {
                vision?.ForceAlert(info.Instigator.transform);
                _targetPlayer = info.Instigator.transform;
                if (CurrentState == EnemyState.Patrol || CurrentState == EnemyState.Suspicious)
                {
                    CurrentState = EnemyState.Chase;
                }
            }

            if (info.FrostSlowDuration > 0f)
            {
                _frostSlowTimer = Mathf.Max(_frostSlowTimer, info.FrostSlowDuration);
                _frostSlowMultiplier = Mathf.Clamp(info.FrostSlowMultiplier, 0.35f, 1f);
            }

            float kbRes = enemyData != null ? enemyData.KnockbackResistance : 0f;
            if (info.KnockbackForce.sqrMagnitude > 0.01f && kbRes < 1f)
            {
                Vector3 kb = info.KnockbackForce * (1f - kbRes) * 0.15f;
                kb.y = 0f;
                transform.position += kb;
            }

            if (isBoss && enemyData != null)
            {
                GameEvents.RaiseBossHealthChanged(enemyData.EnemyName, _currentHealth, MaxHealth);
            }
            _worldHealthBar?.SetHealth(_currentHealth, MaxHealth);
            _procAnim?.TriggerHitFlash(Color.white);
            GameEvents.RaiseDamageDealt(info.HitPoint != default ? info.HitPoint : transform.position, info.Amount, info.FrostSlowDuration > 0f);

            if (_currentHealth <= 0f)
            {
                Die();
            }
            else
            {
                if (animator != null) animator.SetTrigger(GameConstants.AnimatorParams.HitTrigger);
                AudioClip hurtClip = (enemyData != null && enemyData.HurtSFX != null) ? enemyData.HurtSFX : ProceduralAudioBank.Hit;
                AudioManager.Instance?.PlaySFX(hurtClip, 0.7f);
            }
        }

        public void Stun(float duration)
        {
            if (!IsAlive || duration <= 0f) return;
            CurrentState = EnemyState.Stunned;
            _stunTimer = duration;
            StopMovement();
        }

        protected virtual void Die()
        {
            CurrentState = EnemyState.Dead;
            StopMovement();

            if (animator != null) animator.SetTrigger(GameConstants.AnimatorParams.DieTrigger);
            AudioClip dieClip = (enemyData != null && enemyData.DieSFX != null) ? enemyData.DieSFX : ProceduralAudioBank.Hit;
            AudioManager.Instance?.PlaySFX(dieClip, 0.85f);
            Environment.WinterVFXHelper.SpawnBurst(transform.position + Vector3.up * 0.8f, new Color(0.85f, 0.95f, 1f, 0.95f), 22, 6f, 0.65f);

            if (enemyData != null && enemyData.DropPrefab != null && Random.Range(0, 100) < enemyData.GiftDropChancePercent)
            {
                Instantiate(enemyData.DropPrefab, transform.position + Vector3.up * 0.5f, Quaternion.identity);
            }

            Collider col = GetComponent<Collider>();
            if (col != null) col.enabled = false;

            LevelManager.Instance?.NotifyEnemyDefeated(this);
            Destroy(gameObject, 1.5f);
        }

        protected void UpdateAnimator(float speed)
        {
            if (animator != null)
            {
                animator.SetFloat(GameConstants.AnimatorParams.Speed, speed);
            }
        }
    }
}
