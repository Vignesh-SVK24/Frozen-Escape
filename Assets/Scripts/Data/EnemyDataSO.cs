using FrozenEscape.Core;
using UnityEngine;

namespace FrozenEscape.Data
{
    [CreateAssetMenu(fileName = "EnemyData", menuName = "Frozen Escape/Enemy Data")]
    public class EnemyDataSO : ScriptableObject
    {
        [Header("Identity")]
        public string EnemyName = "Snow Monster";
        public EnemyType Type = EnemyType.SnowPenguin;

        [Header("Stats")]
        public float MaxHealth = 60f;
        public float PatrolSpeed = 2.8f;
        public float ChaseSpeed = 5.2f;
        public float AttackDamage = 12f;
        public float AttackRange = 2f;
        public float AttackCooldown = 1.3f;
        public float KnockbackResistance = 0f;

        [Header("Stealth & Vision Cone")]
        public float VisionRange = 12f;
        [Range(10f, 180f)]
        public float VisionAngle = 75f;
        public float HearingRadius = 4f;
        public float SuspicionFillRate = 1.2f;
        public float SuspicionDecayRate = 0.45f;
        public float PatrolWaitTime = 1.5f;

        [Header("Rewards & Drops")]
        public int GiftDropChancePercent = 50;
        public GameObject DropPrefab;
        public AudioClip AttackSFX;
        public AudioClip HurtSFX;
        public AudioClip DieSFX;
    }
}
