using UnityEngine;
using Core;

namespace Hub
{
    /// <summary>
    /// Triggers portals to open
    /// </summary>
    public class PortalsActivator : MonoBehaviour
    {
        [SerializeField]
        private PortalGate_Controller[] portals;

        [SerializeField]
        private Rift_Controller[] rifts;

        [SerializeField]
        private string playerTag = "Player";

        private bool _hasTriggered;

        private void Start()
        {
            if (!string.IsNullOrEmpty(GameContext.Instance.LastGameVariant))
                ActivateAll();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_hasTriggered) return;
            if (!other.CompareTag(playerTag)) return;

            ActivateAll();
        }

        private void ActivateAll()
        {
            if (_hasTriggered) return;
            _hasTriggered = true;

            foreach (var portal in portals) portal.F_TogglePortalGate(true);
            foreach (var rift in rifts) rift.F_ToggleRift(true);
        }
    }
}