using FrozenEscape.Core;
using UnityEngine;

namespace FrozenEscape.Player
{
    /// <summary>
    /// Manages the Warmth/Cold survival meter for each player.
    /// Cold drains warmth continuously (faster in blizzard zones), campfires restore warmth,
    /// and freezing (0 warmth) applies a chill slow and frostbite damage.
    /// </summary>
    [RequireComponent(typeof(PlayerController))]
    public class PlayerWarmth : MonoBehaviour
    {
        [Header("Warmth Settings")]
        [SerializeField] private float maxWarmth = 100f;
        [SerializeField] private float baseColdDrainPerSecond = 1.5f;
        [SerializeField] private float freezeDamagePerSecond = 5f;
        [SerializeField] private float freezeSlowThreshold = 25f;

        private PlayerController _player;
        private PlayerCombat _combat;

        private float _currentWarmth;
        private float _extraBlizzardDrain;
        private float _campfireHealRate;
        private int _campfireZoneCount;
        private float _freezeDamageAccumulator;

        public float CurrentWarmth => _currentWarmth;
        public float MaxWarmth => maxWarmth;
        public bool IsInWarmZone => _campfireZoneCount > 0;

        private void Awake()
        {
            _player = GetComponent<PlayerController>();
            _combat = GetComponent<PlayerCombat>();

            if (_player.Stats != null)
            {
                maxWarmth = _player.Stats.MaxWarmth;
            }
            _currentWarmth = maxWarmth;
        }

        private void Start()
        {
            GameEvents.RaisePlayerWarmthChanged(_player.PlayerIndex, _currentWarmth, maxWarmth);
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
            {
                return;
            }

            if (_combat != null && !_combat.IsAlive)
            {
                return;
            }

            float resistance = _player.Stats != null ? _player.Stats.ColdResistance : 0.1f;

            if (IsInWarmZone)
            {
                AddWarmth(_campfireHealRate * Time.deltaTime);
            }
            else
            {
                float drain = (baseColdDrainPerSecond + _extraBlizzardDrain) * (1f - resistance);
                _currentWarmth = Mathf.Max(0f, _currentWarmth - drain * Time.deltaTime);
                GameEvents.RaisePlayerWarmthChanged(_player.PlayerIndex, _currentWarmth, maxWarmth);
            }

            if (_currentWarmth <= freezeSlowThreshold)
            {
                _player.SetWarmthSlowMultiplier(0.65f);
            }
            else
            {
                _player.SetWarmthSlowMultiplier(1f);
            }

            if (_currentWarmth <= 0.01f && _combat != null)
            {
                _freezeDamageAccumulator += freezeDamagePerSecond * Time.deltaTime;
                if (_freezeDamageAccumulator >= 1f)
                {
                    float dmg = Mathf.Floor(_freezeDamageAccumulator);
                    _freezeDamageAccumulator -= dmg;
                    _combat.TakeDamage(new DamageInfo(dmg, TeamId.NeutralProp, null, transform.position));
                }
            }
            else
            {
                _freezeDamageAccumulator = 0f;
            }
        }

        public void SetBaseColdDrain(float drainPerSecond)
        {
            baseColdDrainPerSecond = Mathf.Max(0f, drainPerSecond);
        }

        public void AddBlizzardDrain(float extraDrain) => _extraBlizzardDrain += extraDrain;
        public void RemoveBlizzardDrain(float extraDrain) => _extraBlizzardDrain = Mathf.Max(0f, _extraBlizzardDrain - extraDrain);

        public void EnterCampfire(float warmRatePerSecond)
        {
            _campfireZoneCount++;
            _campfireHealRate = Mathf.Max(_campfireHealRate, warmRatePerSecond);
        }

        public void ExitCampfire()
        {
            _campfireZoneCount = Mathf.Max(0, _campfireZoneCount - 1);
            if (_campfireZoneCount == 0) _campfireHealRate = 0f;
        }

        public void AddWarmth(float amount)
        {
            if (amount <= 0f) return;
            _currentWarmth = Mathf.Min(maxWarmth, _currentWarmth + amount);
            GameEvents.RaisePlayerWarmthChanged(_player.PlayerIndex, _currentWarmth, maxWarmth);
        }

        public void RestoreFullWarmth()
        {
            _currentWarmth = maxWarmth;
            GameEvents.RaisePlayerWarmthChanged(_player.PlayerIndex, _currentWarmth, maxWarmth);
        }
    }
}
