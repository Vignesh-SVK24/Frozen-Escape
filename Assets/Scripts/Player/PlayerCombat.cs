using System.Collections.Generic;
using FrozenEscape.Core;
using FrozenEscape.Data;
using UnityEngine;

namespace FrozenEscape.Player
{
    /// <summary>
    /// Handles player health, melee combos, snowball throwing, weapon swapping, and IDamageable combat.
    /// </summary>
    [RequireComponent(typeof(PlayerController))]
    [RequireComponent(typeof(PlayerInputHandler))]
    public class PlayerCombat : MonoBehaviour, IDamageable
    {
        [Header("Combat & Equipment")]
        [SerializeField] private WeaponDataSO equippedWeapon;
        [SerializeField] private SnowballProjectile snowballPrefab;
        [SerializeField] private Transform throwOrigin;
        [SerializeField] private int startingSnowballs = 12;
        [SerializeField] private int maxSnowballs = 30;
        [SerializeField] private float invulnerabilityDuration = 0.45f;

        [Header("Feedback")]
        [SerializeField] private Animator animator;
        [SerializeField] private AudioClip hurtSFX;
        [SerializeField] private AudioClip defeatSFX;

        private PlayerController _player;
        private PlayerInputHandler _input;
        private ProceduralCharacterAnimator _procAnim;
        private readonly Collider[] _hitBuffer = new Collider[24];

        private float _currentHealth = 100f;
        private float _maxHealth = 100f;
        private float _meleeCooldownTimer;
        private float _throwCooldownTimer;
        private float _invulnTimer;
        private int _comboIndex;
        private float _comboResetTimer;
        private int _snowballAmmo;
        private float _snowballAutoRegenTimer;

        public TeamId Team { get; private set; } = TeamId.CoopPlayers;
        public bool IsAlive => _currentHealth > 0f;
        public float CurrentHealth => _currentHealth;
        public float MaxHealth => _maxHealth;
        public int SnowballAmmo => _snowballAmmo;
        public WeaponDataSO EquippedWeapon => equippedWeapon;

        private void Awake()
        {
            _player = GetComponent<PlayerController>();
            _input = GetComponent<PlayerInputHandler>();
            _procAnim = GetComponent<ProceduralCharacterAnimator>();
            _maxHealth = _player.Stats != null ? _player.Stats.MaxHealth : 100f;
            _currentHealth = _maxHealth;
            _snowballAmmo = startingSnowballs;
        }

        private void Start()
        {
            GameEvents.RaisePlayerHealthChanged(_player.PlayerIndex, _currentHealth, _maxHealth);
            GameEvents.RaisePlayerSnowballsChanged(_player.PlayerIndex, _snowballAmmo);
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
            {
                return;
            }

            if (!IsAlive) return;

            if (_meleeCooldownTimer > 0f) _meleeCooldownTimer -= Time.deltaTime;
            if (_throwCooldownTimer > 0f) _throwCooldownTimer -= Time.deltaTime;
            if (_invulnTimer > 0f) _invulnTimer -= Time.deltaTime;

            if (_comboResetTimer > 0f)
            {
                _comboResetTimer -= Time.deltaTime;
                if (_comboResetTimer <= 0f) _comboIndex = 0;
            }

            // Gentle passive snowball packing in snow so players never get permanently stuck without ammo
            if (_snowballAmmo < 3)
            {
                _snowballAutoRegenTimer += Time.deltaTime;
                if (_snowballAutoRegenTimer >= 3.5f)
                {
                    _snowballAutoRegenTimer = 0f;
                    AddSnowballs(1);
                }
            }

            if (_input.MeleePressed && _meleeCooldownTimer <= 0f)
            {
                PerformMeleeAttack();
            }

            if (_input.ThrowPressed && _throwCooldownTimer <= 0f)
            {
                PerformSnowballThrow();
            }
        }

        public void SetTeam(TeamId newTeam)
        {
            Team = newTeam;
        }

        public void EquipWeapon(WeaponDataSO weapon)
        {
            if (weapon != null) equippedWeapon = weapon;
        }

        public void PerformMeleeAttack()
        {
            float damage = equippedWeapon != null ? equippedWeapon.MeleeDamage : 20f;
            float range = equippedWeapon != null ? equippedWeapon.MeleeRange : 2.2f;
            float arc = equippedWeapon != null ? equippedWeapon.MeleeArcAngle : 115f;
            float cooldown = equippedWeapon != null ? equippedWeapon.MeleeCooldown : 0.4f;
            float knockback = equippedWeapon != null ? equippedWeapon.MeleeKnockback : 6f;

            // 3rd hit of combo deals 35% bonus festive strike damage
            _comboIndex = (_comboIndex % 3) + 1;
            _comboResetTimer = 1.2f;
            if (_comboIndex == 3) damage *= 1.35f;

            _meleeCooldownTimer = cooldown;

            if (animator != null)
            {
                animator.SetInteger(GameConstants.AnimatorParams.ComboIndex, _comboIndex);
                animator.SetTrigger(GameConstants.AnimatorParams.AttackTrigger);
            }
            _procAnim?.TriggerAttackSwing();

            AudioClip swingClip = (equippedWeapon != null && equippedWeapon.SwingSFX != null)
                ? equippedWeapon.SwingSFX
                : ProceduralAudioBank.Swing;
            AudioManager.Instance?.PlaySFX(swingClip, 0.8f);

            int count = Physics.OverlapSphereNonAlloc(transform.position + Vector3.up * 0.9f, range, _hitBuffer);
            HashSet<IDamageable> hitTargets = new HashSet<IDamageable>();

            for (int i = 0; i < count; i++)
            {
                Collider col = _hitBuffer[i];
                if (col.gameObject == gameObject) continue;

                IDamageable target = col.GetComponentInParent<IDamageable>();
                if (target == null || !target.IsAlive || hitTargets.Contains(target)) continue;
                if (!CanDamageTeam(target.Team)) continue;

                Vector3 toTarget = col.transform.position - transform.position;
                toTarget.y = 0f;
                if (toTarget.sqrMagnitude > 0.01f)
                {
                    float angle = Vector3.Angle(transform.forward, toTarget.normalized);
                    if (angle > arc * 0.5f && toTarget.magnitude > 0.9f) continue;
                }

                hitTargets.Add(target);
                Vector3 kb = (toTarget.sqrMagnitude > 0.001f ? toTarget.normalized : transform.forward) * knockback;
                target.TakeDamage(new DamageInfo(damage, Team, gameObject, col.ClosestPoint(transform.position), kb));
            }
        }

        public void PerformSnowballThrow()
        {
            if (_snowballAmmo <= 0) return;

            float damage = equippedWeapon != null ? equippedWeapon.RangedDamage : 15f;
            float speed = equippedWeapon != null ? equippedWeapon.ProjectileSpeed : 22f;
            float cooldown = equippedWeapon != null ? equippedWeapon.RangedCooldown : 0.45f;
            float slowDuration = equippedWeapon != null ? equippedWeapon.FrostSlowDuration : 1.5f;
            float slowMult = equippedWeapon != null ? equippedWeapon.FrostSlowMultiplier : 0.6f;

            _snowballAmmo--;
            _throwCooldownTimer = cooldown;
            GameEvents.RaisePlayerSnowballsChanged(_player.PlayerIndex, _snowballAmmo);

            if (animator != null)
            {
                animator.SetTrigger(GameConstants.AnimatorParams.ThrowTrigger);
            }
            AudioClip throwClip = (equippedWeapon != null && equippedWeapon.ThrowSFX != null)
                ? equippedWeapon.ThrowSFX
                : ProceduralAudioBank.Throw;
            AudioManager.Instance?.PlaySFX(throwClip, 0.8f);

            Vector3 spawnPos = throwOrigin != null
                ? throwOrigin.position
                : transform.position + transform.forward * 0.8f + Vector3.up * 1.25f;

            SnowballProjectile proj = SnowballPool.Instance != null
                ? SnowballPool.Instance.Spawn(spawnPos, transform.rotation)
                : (snowballPrefab != null
                    ? Instantiate(snowballPrefab, spawnPos, transform.rotation)
                    : SnowballProjectile.CreateRuntimeFallback(spawnPos, transform.rotation));

            proj.Launch(transform.forward, speed, damage, Team, gameObject, slowDuration, slowMult);
        }

        private bool CanDamageTeam(TeamId targetTeam)
        {
            if (targetTeam == TeamId.NeutralProp) return true;
            if (Team == TeamId.CoopPlayers && targetTeam == TeamId.CoopPlayers) return false;
            return targetTeam != Team;
        }

        public void TakeDamage(DamageInfo info)
        {
            if (!IsAlive || _invulnTimer > 0f || _player.IsDashing) return;
            if (info.SourceTeam == Team && Team == TeamId.CoopPlayers) return;

            _currentHealth = Mathf.Max(0f, _currentHealth - info.Amount);
            _invulnTimer = invulnerabilityDuration;

            if (info.KnockbackForce.sqrMagnitude > 0.01f)
            {
                _player.ApplyKnockback(info.KnockbackForce);
            }

            if (info.FrostSlowDuration > 0f)
            {
                _player.ApplyFrostSlow(info.FrostSlowDuration, info.FrostSlowMultiplier);
            }

            GameEvents.RaisePlayerHealthChanged(_player.PlayerIndex, _currentHealth, _maxHealth);
            GameEvents.RaiseDamageDealt(info.HitPoint != default ? info.HitPoint : transform.position, info.Amount, info.FrostSlowDuration > 0f);
            _procAnim?.TriggerHitFlash(new Color(1f, 0.3f, 0.3f));

            if (_currentHealth <= 0f)
            {
                if (animator != null) animator.SetTrigger(GameConstants.AnimatorParams.DieTrigger);
                AudioManager.Instance?.PlaySFX(defeatSFX != null ? defeatSFX : ProceduralAudioBank.Hit, 0.9f);
                GameEvents.RaisePlayerDefeated(_player.PlayerIndex);
                LevelManager.Instance?.NotifyPlayerDefeated(_player.PlayerIndex);
            }
            else
            {
                if (animator != null) animator.SetTrigger(GameConstants.AnimatorParams.HitTrigger);
                AudioManager.Instance?.PlaySFX(hurtSFX != null ? hurtSFX : ProceduralAudioBank.Hit, 0.75f);
            }
        }

        public void Heal(float amount)
        {
            if (amount <= 0f || !IsAlive) return;
            _currentHealth = Mathf.Min(_maxHealth, _currentHealth + amount);
            GameEvents.RaisePlayerHealthChanged(_player.PlayerIndex, _currentHealth, _maxHealth);
        }

        public void ReviveFull()
        {
            _currentHealth = _maxHealth;
            _invulnTimer = 1f;
            GameEvents.RaisePlayerHealthChanged(_player.PlayerIndex, _currentHealth, _maxHealth);
        }

        public void AddSnowballs(int count)
        {
            _snowballAmmo = Mathf.Clamp(_snowballAmmo + count, 0, maxSnowballs);
            GameEvents.RaisePlayerSnowballsChanged(_player.PlayerIndex, _snowballAmmo);
        }
    }
}
