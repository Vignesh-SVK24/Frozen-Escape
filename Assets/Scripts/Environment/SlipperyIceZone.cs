using FrozenEscape.Player;
using UnityEngine;

namespace FrozenEscape.Environment
{
    /// <summary>
    /// Applies low-friction slippery ice physics to any player walking across this surface.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class SlipperyIceZone : MonoBehaviour
    {
        private void Awake()
        {
            GetComponent<Collider>().isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            PlayerController player = other.GetComponentInParent<PlayerController>();
            player?.EnterIceZone();
        }

        private void OnTriggerExit(Collider other)
        {
            PlayerController player = other.GetComponentInParent<PlayerController>();
            player?.ExitIceZone();
        }
    }
}
