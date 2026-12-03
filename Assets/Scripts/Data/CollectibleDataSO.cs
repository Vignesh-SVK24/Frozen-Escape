using FrozenEscape.Core;
using UnityEngine;

namespace FrozenEscape.Data
{
    [CreateAssetMenu(fileName = "CollectibleData", menuName = "Frozen Escape/Collectible Data")]
    public class CollectibleDataSO : ScriptableObject
    {
        public CollectibleType Type = CollectibleType.Gift;
        public string DisplayName = "Christmas Gift";
        public int Value = 1;
        public float HealthRestore = 0f;
        public float WarmthRestore = 0f;
        public int SnowballsRestore = 0;
        public AudioClip PickupSFX;
        public GameObject PickupVFXPrefab;
    }
}
