using UnityEngine;

namespace Player
{
    public class PlayerCamera : MonoBehaviour
    {
        [SerializeField] private float RotationSpeed = 25f;
        [SerializeField] private float PositionSmoothDamp = 0.025f;
        [SerializeField] private Transform Rig; // The root transform of the camera rig
        [SerializeField] private Transform Pivot; // The point at which the camera pivots around
        [SerializeField] private Camera Camera;

        private Vector3 _cameraVelocity;


        private void Start()
        {
            //Cursor.lockState = CursorLockMode.Locked;
        }

        public void SetPosition(Vector3 position)
        {
            Rig.position = Vector3.SmoothDamp(Rig.position, position, ref _cameraVelocity, PositionSmoothDamp);
        }

        public void SetControlRotation(Vector2 controlRotation)
        {
            // Y Rotation (Yaw Rotation)
            Quaternion rigTargetLocalRotation = Quaternion.Euler(0.0f, controlRotation.y, 0.0f);

            // X Rotation (Pitch Rotation)
            Quaternion pivotTargetLocalRotation = Quaternion.Euler(controlRotation.x, 0.0f, 0.0f);

            if (RotationSpeed > 0.0f)
            {
                Rig.localRotation = Quaternion.Slerp(Rig.localRotation, rigTargetLocalRotation, RotationSpeed * Time.deltaTime);
                Pivot.localRotation = Quaternion.Slerp(Pivot.localRotation, pivotTargetLocalRotation, RotationSpeed * Time.deltaTime);
            }
            else
            {
                Rig.localRotation = rigTargetLocalRotation;
                Pivot.localRotation = pivotTargetLocalRotation;
            }
        }
    }
}
