using System;
using UnityEngine;

namespace FollowCamera
{
    [Serializable]
    public class MouseMove
    {
        private const float MinimumX = -90f;
        private const float MaximumX = 90f;
        private Quaternion m_CharacterTargetRot;
        private Quaternion m_CameraTargetRot;
        private bool m_cursorIsLocked = true;

        public void CursorInit()
        {
             Cursor.lockState = CursorLockMode.Locked;
        }

        public void CursorReactivate()
        {
            Cursor.lockState = CursorLockMode.None;
        }
        public void Init(Transform character, Transform camera)
        {
            m_CharacterTargetRot = character.localRotation;
            m_CameraTargetRot = camera.localRotation;
        }
        public void LookRotation(Transform character, Transform camera)
        {
           
            float yRot = Input.GetAxis("Mouse X") * 2f;
            float xRot = Input.GetAxis("Mouse Y") * 2f;
           
            m_CharacterTargetRot *= Quaternion.Euler (0f, yRot, 0f);
            m_CameraTargetRot *= Quaternion.Euler (-xRot, 0f, 0f);

            m_CameraTargetRot = ClampRotationAroundXAxis(m_CameraTargetRot);

            character.localRotation = m_CharacterTargetRot;
            camera.localRotation = m_CameraTargetRot;      
        }

        Quaternion ClampRotationAroundXAxis(Quaternion q)
        {
            q.x /= q.w;
            q.y /= q.w;
            q.z /= q.w;
            q.w = 1.0f;

            float angleX = 2f * Mathf.Rad2Deg * Mathf.Atan (q.x);

            angleX = Mathf.Clamp (angleX, MinimumX, MaximumX);

            q.x = Mathf.Tan (0.5f * Mathf.Deg2Rad * angleX);

            return q;
        }
    }
}