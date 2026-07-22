using UnityEngine;
using Cinemachine;

namespace Player.HubSpecific
{
    /// <summary>
    /// Handles cursor lock state for the hub's free-look camera.
    /// The actual mouse - camera mapping is done by Cinemachine internally
    /// via the "Mouse X" and "Mouse Y" input axes. This script's job is
    /// to lock the cursor while playing and release it when needed.
    /// </summary>
    public class HubCameraInput : MonoBehaviour
    {
        [SerializeField]
        private CinemachineFreeLook freeLookCamera;

        [SerializeField]
        private float xAxisSpeed = 300f;

        [SerializeField]
        private float yAxisSpeed = 2f;

        private bool _cursorLocked;

        private void OnDestroy()
        {
            SetActive(false);
        }

        public void SetActive(bool active)
        {
            if (active)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                ApplyCameraSpeeds(xAxisSpeed, yAxisSpeed);
            }
            else
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                ApplyCameraSpeeds(0, 0);
            }
        }

        private void ApplyCameraSpeeds(float x, float y)
        {
            if (freeLookCamera == null) return;
            freeLookCamera.m_XAxis.m_MaxSpeed = x;
            freeLookCamera.m_YAxis.m_MaxSpeed = y;
        }
    }
}