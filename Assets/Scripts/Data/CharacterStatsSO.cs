using UnityEngine;

namespace FrozenEscape.Data
{
    [CreateAssetMenu(fileName = "CharacterStats", menuName = "Frozen Escape/Character Stats")]
    public class CharacterStatsSO : ScriptableObject
    {
        [Header("Identity")]
        public string CharacterName = "Winter Explorer";
        public Color AccentColor = Color.cyan;

        [Header("Vitality & Warmth")]
        public float MaxHealth = 100f;
        public float MaxWarmth = 100f;
        [Range(0f, 0.8f)]
        public float ColdResistance = 0.1f;

        [Header("Locomotion")]
        public float WalkSpeed = 6.5f;
        public float SprintSpeed = 9.5f;
        public float RotationSpeed = 12f;
        public float JumpForce = 7.5f;
        public float Gravity = -22f;

        [Header("Dash / Dodge")]
        public float DashSpeed = 15f;
        public float DashDuration = 0.22f;
        public float DashCooldown = 1.1f;

        [Header("Ice Physics")]
        public float NormalAcceleration = 18f;
        public float IceAcceleration = 3.2f;
        public float IceFriction = 1.6f;
    }
}
