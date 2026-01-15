using UnityEngine;

namespace Player
{
    public enum ERotationBehavior
    {
        OrientRotationToMovement,
        UseControlRotation
    }

    [System.Serializable]
    public class RotationSettings
    {
        [Header("Control Rotation")]
        public float MinPitchAngle = -45.0f;
        public float MaxPitchAngle = 75.0f;

        [Header("Character Orientation")]
        public ERotationBehavior RotationBehavior = ERotationBehavior.OrientRotationToMovement;
        public float MinRotationSpeed = 600.0f; // The turn speed when the player is at max speed (in degrees/second)
        public float MaxRotationSpeed = 1200.0f; // The turn speed when the player is stationary (in degrees/second)
    }

    [System.Serializable]
    public class MovementSettings
    {
        public float Acceleration = 25.0f;
        public float Deceleration = 25.0f;
        public float MaxHorizontalSpeed = 8.0f;
    }




    public class Character : MonoBehaviour
    {

        [SerializeField] private PlayerController _controller;
        [SerializeField] private MovementSettings _movementSettings;
        [SerializeField] private RotationSettings _rotationSettings;

        private CharacterController _characterController;

        private float _targetHorizontalSpeed;
        private float _horizontalSpeed; 

        private Vector2 _controlRotation; // X (Pitch), Y (Yaw)
        private Vector3 _movementInput;
        private Vector3 _lastMovementInput;
        private bool _hasMovementInput;



        private void Awake()
        {
            _controller.Init();
            _controller.Character = this;

            _characterController = GetComponent<CharacterController>();
        }

        private void Update()
        {
            _controller.OnCharacterUpdate();
        }

        private void FixedUpdate()
        {
            Tick(Time.deltaTime);
            _controller.OnCharacterFixedUpdate();
        }

        private void Tick(float deltaTime)
        {
            UpdateHorizontalSpeed(deltaTime);

            Vector3 movement = _horizontalSpeed * GetMovementInput();
            movement.y = 0f;

            if(movement.sqrMagnitude > 0.0f)
            {
                _characterController.Move(movement * deltaTime);
                OrientToTargetRotation(movement, deltaTime);
            }


        }

        public void SetMovementInput(Vector3 movementInput)
        {
            bool hasMovementInput = movementInput.sqrMagnitude > 0.0f;

            if (_hasMovementInput && !hasMovementInput)
            {
                _lastMovementInput = _movementInput;
            }

            _movementInput = movementInput;
            _hasMovementInput = hasMovementInput;
        }

        private Vector3 GetMovementInput()
        {
            Vector3 movementInput = _hasMovementInput ? _movementInput : _lastMovementInput;
            if (movementInput.sqrMagnitude > 1f)
            {
                movementInput.Normalize();
            }

            return movementInput;
        }

        public Vector2 GetControlRotation()
        {
            return _controlRotation;
        }

        public void SetControlRotation(Vector2 controlRotation)
        {
            // Adjust the pitch angle (X Rotation)
            float pitchAngle = controlRotation.x;
            pitchAngle %= 360.0f;
            pitchAngle = Mathf.Clamp(pitchAngle, _rotationSettings.MinPitchAngle, _rotationSettings.MaxPitchAngle);

            // Adjust the yaw angle (Y Rotation)
            float yawAngle = controlRotation.y;
            yawAngle %= 360.0f;

            _controlRotation = new Vector2(pitchAngle, yawAngle);
        }



        private void UpdateHorizontalSpeed(float deltaTime)
        {
            Vector3 movementInput = _movementInput;
            if (movementInput.sqrMagnitude > 1.0f)
            {
                movementInput.Normalize();
            }

            _targetHorizontalSpeed = movementInput.magnitude * _movementSettings.MaxHorizontalSpeed;
            float acceleration = _hasMovementInput ? _movementSettings.Acceleration : _movementSettings.Deceleration;

            _horizontalSpeed = Mathf.MoveTowards(_horizontalSpeed, _targetHorizontalSpeed, acceleration * deltaTime);
        }



        private void OrientToTargetRotation(Vector3 horizontalMovement, float deltaTime)
        {
            if (_rotationSettings.RotationBehavior == ERotationBehavior.OrientRotationToMovement && horizontalMovement.sqrMagnitude > 0.0f)
            {
                float rotationSpeed = Mathf.Lerp(
                    _rotationSettings.MaxRotationSpeed, _rotationSettings.MinRotationSpeed, _horizontalSpeed / _targetHorizontalSpeed);

                Quaternion targetRotation = Quaternion.LookRotation(horizontalMovement, Vector3.up);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * deltaTime);
            }
            else if (_rotationSettings.RotationBehavior == ERotationBehavior.UseControlRotation)
            {
                Quaternion targetRotation = Quaternion.Euler(0.0f, _controlRotation.y, 0.0f);
                transform.rotation = targetRotation;
            }
        }
    }
}
