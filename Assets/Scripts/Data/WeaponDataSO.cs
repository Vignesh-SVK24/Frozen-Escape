using UnityEngine;

namespace FrozenEscape.Data
{
    [CreateAssetMenu(fileName = "WeaponData", menuName = "Frozen Escape/Weapon Data")]
    public class WeaponDataSO : ScriptableObject
    {
        [Header("Weapon Identity")]
        public string WeaponName = "Candy Cane Striker";
        public Sprite Icon;

        [Header("Melee Combat")]
        public float MeleeDamage = 20f;
        public float MeleeRange = 2.1f;
        public float MeleeArcAngle = 110f;
        public float MeleeCooldown = 0.42f;
        public float MeleeKnockback = 6f;

        [Header("Ranged Snowball / Frost Shot")]
        public float RangedDamage = 15f;
        public float ProjectileSpeed = 22f;
        public float RangedCooldown = 0.5f;
        public float FrostSlowDuration = 1.5f;
        [Range(0.2f, 1f)]
        public float FrostSlowMultiplier = 0.6f;

        [Header("Audio / VFX")]
        public AudioClip SwingSFX;
        public AudioClip ThrowSFX;
    }
}
