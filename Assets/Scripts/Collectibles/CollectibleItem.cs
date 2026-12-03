using FrozenEscape.Core;
using FrozenEscape.Data;
using FrozenEscape.Player;
using UnityEngine;

namespace FrozenEscape.Collectibles
{
    /// <summary>
    /// Floating rotating collectible item (Gifts, Keys, Stars, Candies, Sweets, Hot Cocoa, Snowballs).
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class CollectibleItem : MonoBehaviour
    {
        [SerializeField] private CollectibleDataSO data;
        [SerializeField] private CollectibleType fallbackType = CollectibleType.Gift;
        [SerializeField] private int fallbackValue = 1;
        [SerializeField] private float rotateSpeed = 75f;
        [SerializeField] private float bobHeight = 0.2f;
        [SerializeField] private float bobSpeed = 2.5f;

        private Vector3 _startPos;
        private bool _collected;

        private void Awake()
        {
            GetComponent<Collider>().isTrigger = true;
            _startPos = transform.position;
        }

        private void Update()
        {
            transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.World);
            float yOffset = Mathf.Sin(Time.time * bobSpeed) * bobHeight;
            transform.position = _startPos + Vector3.up * yOffset;
        }

        public void ConfigureFallback(CollectibleType type, int value = 1)
        {
            fallbackType = type;
            fallbackValue = value;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_collected) return;

            PlayerController player = other.GetComponentInParent<PlayerController>();
            if (player == null) return;

            _collected = true;

            CollectibleType type = data != null ? data.Type : fallbackType;
            int value = data != null ? data.Value : fallbackValue;

            PlayerCombat combat = player.GetComponent<PlayerCombat>();
            PlayerWarmth warmth = player.GetComponent<PlayerWarmth>();

            if (data != null)
            {
                if (data.HealthRestore > 0f) combat?.Heal(data.HealthRestore);
                if (data.WarmthRestore > 0f) warmth?.AddWarmth(data.WarmthRestore);
                if (data.SnowballsRestore > 0) combat?.AddSnowballs(data.SnowballsRestore);
                if (data.PickupVFXPrefab != null) Instantiate(data.PickupVFXPrefab, transform.position, Quaternion.identity);
                AudioManager.Instance?.PlaySFX(data.PickupSFX != null ? data.PickupSFX : ProceduralAudioBank.Pickup, 0.85f);
            }
            else
            {
                if (type == CollectibleType.HotCocoa) warmth?.AddWarmth(35f);
                if (type == CollectibleType.SnowballPack) combat?.AddSnowballs(6);
                if (type == CollectibleType.Candy || type == CollectibleType.Sweet) combat?.Heal(10f);
                AudioManager.Instance?.PlaySFX(ProceduralAudioBank.Pickup, 0.8f);
                Environment.WinterVFXHelper.SpawnBurst(transform.position, new Color(1f, 0.88f, 0.35f), 12, 4f, 0.45f);
            }

            LevelManager.Instance?.NotifyCollectiblePickedUp(type, value);
            Destroy(gameObject);
        }
    }
}
