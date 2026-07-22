using UnityEngine;

namespace SnakeGame.Variant.Reverse.Pickup
{
    /// <summary>
    /// Visual presentation for a pickup.
    /// Flickers the renderer during the final moments before it despawns.
    /// </summary>
    public class PickupView : MonoBehaviour
    {
        [Header("Rotation")]
        [SerializeField]
        private float xTilt = 30f;

        [SerializeField]
        private float spinSpeed = 90f;

        [Header("Flicker")]
        [SerializeField]
        private float warningThreshold = 3f;

        [SerializeField]
        private float flickerInterval = 0.3f;

        private Pickup _pickup;
        private MeshRenderer _renderer;
        private float _flickerAccumulator;
        private float _spinAngle;

        public void Initialize(Pickup pickup)
        {
            _pickup = pickup;
            _renderer = GetComponent<MeshRenderer>();
            _renderer.enabled = true;
            _spinAngle = 0f;
        }

        private void Update()
        {
            if (_pickup == null) return;

            _spinAngle += spinSpeed * Time.deltaTime;
            transform.localRotation = Quaternion.AngleAxis(xTilt, Vector3.right)
                                      * Quaternion.AngleAxis(_spinAngle, Vector3.up);

            if (_pickup.RemainingTime > warningThreshold) return;

            _flickerAccumulator += Time.deltaTime;
            if (_flickerAccumulator >= flickerInterval)
            {
                _flickerAccumulator -= flickerInterval;
                _renderer.enabled = !_renderer.enabled;
            }
        }
    }
}