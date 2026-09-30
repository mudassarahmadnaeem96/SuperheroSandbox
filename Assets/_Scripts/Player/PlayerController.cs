using UnityEngine;

namespace Superhero.Player
{
    [RequireComponent(typeof(PlayerInputReader))]
    [RequireComponent(typeof(PlayerMotor))]
    public sealed class PlayerController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform cameraTransform;

        [Header("Camera")]
        [SerializeField] private float cameraSensitivity = 0.1f;
        [SerializeField] private float cameraPitchMin = -35f;
        [SerializeField] private float cameraPitchMax = 70f;

        private PlayerInputReader inputReader;
        private PlayerMotor motor;

        private float cameraPitch;

        private void Awake()
        {
            inputReader = GetComponent<PlayerInputReader>();
            motor = GetComponent<PlayerMotor>();
        }

        private void Update()
        {
            if (cameraTransform == null)
            {
                return;
            }

            HandleCameraLook();

            motor.Move(
                inputReader.MoveInput,
                inputReader.SprintHeld,
                inputReader.JumpPressed,
                cameraTransform
            );
        }

        private void HandleCameraLook()
        {
            Vector2 lookInput = inputReader.LookInput;

            if (lookInput.sqrMagnitude < 0.001f)
            {
                return;
            }

            float yaw = lookInput.x * cameraSensitivity;
            float pitch = lookInput.y * cameraSensitivity;

            transform.Rotate(
                Vector3.up,
                yaw,
                Space.World
            );

            cameraPitch -= pitch;

            cameraPitch = Mathf.Clamp(
                cameraPitch,
                cameraPitchMin,
                cameraPitchMax
            );

            cameraTransform.localRotation =
                Quaternion.Euler(
                    cameraPitch,
                    0f,
                    0f
                );
        }
    }
}