using System.Collections.Generic;
using FrozenEscape.Player;
using UnityEngine;

namespace FrozenEscape.Core
{
    /// <summary>
    /// Reusable object pool for SnowballProjectiles to eliminate Instantiate/Destroy GC spikes
    /// during intense PvP duels and Snowman battles on PC and Android.
    /// </summary>
    public class SnowballPool : MonoBehaviour
    {
        public static SnowballPool Instance { get; private set; }

        [SerializeField] private SnowballProjectile prefab;
        [SerializeField] private int prewarmCount = 16;

        private readonly Queue<SnowballProjectile> _pool = new Queue<SnowballProjectile>();

        private void Awake()
        {
            Instance = this;
            for (int i = 0; i < prewarmCount; i++)
            {
                SnowballProjectile proj = CreateInstance();
                proj.gameObject.SetActive(false);
                _pool.Enqueue(proj);
            }
        }

        public SnowballProjectile Spawn(Vector3 position, Quaternion rotation)
        {
            SnowballProjectile proj = _pool.Count > 0 ? _pool.Dequeue() : CreateInstance();
            if (proj == null) proj = CreateInstance();

            proj.transform.SetPositionAndRotation(position, rotation);
            proj.gameObject.SetActive(true);
            return proj;
        }

        public void Return(SnowballProjectile proj)
        {
            if (proj == null) return;
            proj.gameObject.SetActive(false);
            _pool.Enqueue(proj);
        }

        private SnowballProjectile CreateInstance()
        {
            SnowballProjectile proj = prefab != null
                ? Instantiate(prefab, transform)
                : SnowballProjectile.CreateRuntimeFallback(Vector3.zero, Quaternion.identity);
            proj.transform.SetParent(transform, true);
            proj.SetPoolOwner(this);
            return proj;
        }
    }
}
