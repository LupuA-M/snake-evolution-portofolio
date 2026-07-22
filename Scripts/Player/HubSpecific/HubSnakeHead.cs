using Core;
using UnityEngine;

namespace Player.HubSpecific
{
    /// <summary>
    /// Controls the hub snake's head: reads input, moves and rotates the head
    /// using a kinematic Rigidbody.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class HubSnakeHead : MonoBehaviour
    {
        [Header("Anchor")]
        [SerializeField]
        private Transform snakeRoot;

        [SerializeField]
        private Transform initialSpawnAnchor;

        [SerializeField]
        private Transform returnSpawnAnchor;

        [Header("Movement")]
        [SerializeField]
        private float moveSpeed = 2f;

        [SerializeField]
        private float turnSpeed = 90f; // degrees per second

        private Rigidbody _rigidbody;

        private bool _isMovingForward;
        private float _turnInput; // -1 = left, 0 = none, +1 = right

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody>();

            ApplySpawnAnchor();
        }

        private void Update()
        {
            _isMovingForward = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow);

            var turn = 0f;
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) turn -= 1f;

            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) turn += 1f;

            _turnInput = turn;
        }

        private void FixedUpdate()
        {
            if (_turnInput != 0f)
            {
                var deltaAngle = _turnInput * turnSpeed * Time.fixedDeltaTime;
                var deltaRotation = Quaternion.Euler(0f, deltaAngle, 0f);
                _rigidbody.MoveRotation(_rigidbody.rotation * deltaRotation);
            }

            if (_isMovingForward)
                _rigidbody.velocity = transform.forward * moveSpeed;
            else
                // Zero out velocity when not pressing W,
                // otherwise the player keep sliding due to inertia.
                _rigidbody.velocity = Vector3.zero;
        }

        public void SetActive(bool active)
        {
            enabled = active;
            if (!active) _rigidbody.velocity = Vector3.zero;
        }

        private void ApplySpawnAnchor()
        {
            var lastVariant = GameContext.Instance != null ? GameContext.Instance.LastGameVariant : null;
            var isReturning = !string.IsNullOrEmpty(lastVariant);
            var anchor = isReturning ? returnSpawnAnchor : initialSpawnAnchor;

            if (anchor == null || snakeRoot == null)
            {
                Debug.LogWarning(
                    $"[HubSnakeHead] Spawn anchor or snakeRoot not assigned ({(isReturning ? "return" : "initial")}).");
                return;
            }

            snakeRoot.position = anchor.position;
            snakeRoot.rotation = anchor.rotation;

            // The Rigidbody caches its world transform at scene load. Moving the parent
            // changes the head's Transform but not the Rigidbody's internal state, so
            // the next FixedUpdate would snap us back. Sync explicitly to prevent that.
            _rigidbody.position = transform.position;
            _rigidbody.rotation = transform.rotation;
        }
    }
}