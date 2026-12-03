using UnityEngine;

namespace FrozenEscape.Core
{
    /// <summary>
    /// Unified damage interface implemented by Players, Enemies, Bosses, and Destructible Props.
    /// </summary>
    public interface IDamageable
    {
        TeamId Team { get; }
        bool IsAlive { get; }
        float CurrentHealth { get; }
        float MaxHealth { get; }

        void TakeDamage(DamageInfo info);
    }

    /// <summary>
    /// Structured payload passed when any entity deals damage.
    /// </summary>
    public struct DamageInfo
    {
        public float Amount;
        public TeamId SourceTeam;
        public GameObject Instigator;
        public Vector3 HitPoint;
        public Vector3 KnockbackForce;
        public float FrostSlowDuration;
        public float FrostSlowMultiplier;

        public DamageInfo(
            float amount,
            TeamId sourceTeam,
            GameObject instigator = null,
            Vector3 hitPoint = default,
            Vector3 knockbackForce = default,
            float frostSlowDuration = 0f,
            float frostSlowMultiplier = 1f)
        {
            Amount = amount;
            SourceTeam = sourceTeam;
            Instigator = instigator;
            HitPoint = hitPoint;
            KnockbackForce = knockbackForce;
            FrostSlowDuration = frostSlowDuration;
            FrostSlowMultiplier = frostSlowMultiplier;
        }
    }
}
