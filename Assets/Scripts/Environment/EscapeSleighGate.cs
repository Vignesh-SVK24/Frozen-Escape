using FrozenEscape.Core;
using FrozenEscape.Player;
using UnityEngine;

namespace FrozenEscape.Environment
{
    /// <summary>
    /// Locked Exit Gate / Santa's Escape Sleigh.
    /// Unlocks once level keys/gifts/boss conditions are met; triggers LevelComplete when a player reaches it.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class EscapeSleighGate : MonoBehaviour
    {
        [Header("Visuals & Audio")]
        [SerializeField] private Renderer gateStatusIndicator;
        [SerializeField] private Light beaconLight;
        [SerializeField] private Color lockedColor = new Color(0.95f, 0.25f, 0.25f, 1f);
        [SerializeField] private Color unlockedColor = new Color(0.2f, 1f, 0.45f, 1f);
        [SerializeField] private AudioClip unlockSFX;
        [SerializeField] private AudioClip escapeSFX;

        public bool IsUnlocked { get; private set; }

        private void Awake()
        {
            GetComponent<Collider>().isTrigger = true;
            RefreshVisuals();
        }

        public void SetUnlocked(bool unlocked)
        {
            bool newlyUnlocked = !IsUnlocked && unlocked;
            IsUnlocked = unlocked;
            RefreshVisuals();

            if (newlyUnlocked)
            {
                AudioManager.Instance?.PlaySFX(unlockSFX, 0.9f);
            }
        }

        private void RefreshVisuals()
        {
            Color targetColor = IsUnlocked ? unlockedColor : lockedColor;
            if (gateStatusIndicator != null)
            {
                gateStatusIndicator.material.color = targetColor;
            }
            if (beaconLight != null)
            {
                beaconLight.color = targetColor;
                beaconLight.intensity = IsUnlocked ? 3.5f : 1.2f;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!IsUnlocked) return;

            PlayerController player = other.GetComponentInParent<PlayerController>();
            if (player == null) return;

            PlayerCombat combat = player.GetComponent<PlayerCombat>();
            if (combat != null && !combat.IsAlive) return;

            AudioManager.Instance?.PlaySFX(escapeSFX, 1f);
            LevelManager.Instance?.CompleteLevel();
        }
    }
}
