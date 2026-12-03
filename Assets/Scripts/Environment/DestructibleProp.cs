using FrozenEscape.Core;
using UnityEngine;

namespace FrozenEscape.Environment
{
    /// <summary>
    /// Destructible Christmas garden decorations (ornaments, candy canes, gift stacks, trees)
    /// for Level 1. Breaking enough decorations awakens Angry Santa!
    /// </summary>
    public class DestructibleProp : MonoBehaviour, IDamageable
    {
        [Header("Decoration Settings")]
        [SerializeField] private float maxHealth = 20f;
        [SerializeField] private bool countsAsGardenDecoration = true;
        [SerializeField] private GameObject shatterVFXPrefab;
        [SerializeField] private GameObject dropCollectiblePrefab;
        [SerializeField] private AudioClip shatterSFX;

        private float _currentHealth;
        private Vector3 _baseScale;

        public TeamId Team => TeamId.NeutralProp;
        public bool IsAlive => _currentHealth > 0f;
        public float CurrentHealth => _currentHealth;
        public float MaxHealth => maxHealth;

        private void Awake()
        {
            _currentHealth = maxHealth;
            _baseScale = transform.localScale;
        }

        public void TakeDamage(DamageInfo info)
        {
            if (!IsAlive) return;

            _currentHealth = Mathf.Max(0f, _currentHealth - info.Amount);

            // Subtle wobble feedback when hit
            transform.localScale = _baseScale * 0.9f;
            Invoke(nameof(RestoreScale), 0.1f);

            if (_currentHealth <= 0f)
            {
                BreakProp();
            }
        }

        private void RestoreScale()
        {
            if (this != null) transform.localScale = _baseScale;
        }

        private void BreakProp()
        {
            if (shatterVFXPrefab != null)
            {
                Instantiate(shatterVFXPrefab, transform.position + Vector3.up * 0.5f, Quaternion.identity);
            }
            else
            {
                WinterVFXHelper.SpawnBurst(transform.position + Vector3.up * 0.7f, new Color(1f, 0.35f, 0.3f), 18, 6f, 0.65f);
                WinterVFXHelper.SpawnBurst(transform.position + Vector3.up * 0.7f, new Color(0.25f, 0.85f, 0.35f), 14, 5f, 0.65f);
            }

            if (dropCollectiblePrefab != null)
            {
                Instantiate(dropCollectiblePrefab, transform.position + Vector3.up * 0.5f, Quaternion.identity);
            }

            AudioManager.Instance?.PlaySFXAtPosition(shatterSFX != null ? shatterSFX : ProceduralAudioBank.Hit, transform.position, 0.85f);

            if (countsAsGardenDecoration)
            {
                LevelManager.Instance?.NotifyDecorationDestroyed();
            }

            Destroy(gameObject);
        }
    }
}
