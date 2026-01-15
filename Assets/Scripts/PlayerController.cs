using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Player
{
    public class PlayerController : MonoBehaviour
    {

        public bool IsMoving {
            get => _animator.GetBool("isMoving");
            private set 
            {
                if(IsMoving != value)
                {
                    _animator.SetBool("isMoving", value);
                }
            }
        }
        public Character Character;

        [SerializeField] private float _controlRotationSensitivity = 1.0f;
        [SerializeField] private PlayerCamera _playerCamera;

        private PlayerInputComponent _playerInput;
        private Animator _animator;

        public void Init()
        {
            _playerInput = GetComponent<PlayerInputComponent>();
            _animator = GetComponent<Animator>();

            if(_playerCamera == null)
            {
                _playerCamera = FindObjectOfType<PlayerCamera>();
            }
        }

        public void OnCharacterUpdate()
        {
            UpdateControlRotation();
            Character.SetMovementInput(GetMovementInput()); 
        }

        public void OnCharacterFixedUpdate()
        {
            _playerCamera.SetPosition(Character.transform.position);
            _playerCamera.SetControlRotation(Character.GetControlRotation());
        }

        private void UpdateControlRotation()
        {
            Vector2 camInput = _playerInput.CameraInput;
            Vector2 controlRotation = Character.GetControlRotation();

            // Adjust the pitch angle (X Rotation)
            float pitchAngle = controlRotation.x;
            pitchAngle -= camInput.y * _controlRotationSensitivity;

            // Adjust the yaw angle (Y Rotation)
            float yawAngle = controlRotation.y;
            yawAngle += camInput.x * _controlRotationSensitivity;

            controlRotation = new Vector2(pitchAngle, yawAngle);
            Character.SetControlRotation(controlRotation);
        }

        private Vector3 GetMovementInput()
        {
            // Calculate the move direction relative to the character's yaw rotation
            Quaternion yawRotation = Quaternion.Euler(0.0f, Character.GetControlRotation().y, 0.0f);
            Vector3 forward = yawRotation * Vector3.forward;
            Vector3 right = yawRotation * Vector3.right;
            Vector3 movementInput = (forward * _playerInput.MoveInput.y + right * _playerInput.MoveInput.x);

            if (movementInput.sqrMagnitude > 1f)
            {
                movementInput.Normalize();
            }

            if(_playerInput.HasMoveInput != IsMoving)
            {
                IsMoving = _playerInput.HasMoveInput;
            }

            return movementInput;
        }
    }
}
