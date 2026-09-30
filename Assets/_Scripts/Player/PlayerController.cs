using UnityEngine;
using Superhero.Powers;

namespace Superhero.Player
{
    [RequireComponent(typeof(PlayerInputReader))]
    [RequireComponent(typeof(PlayerMotor))]
    [RequireComponent(typeof(FlightPower))]
    public sealed class PlayerController : MonoBehaviour
    {
        public PlayerMovementState MovementState { get; private set; }
        [Header("References")]
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private PlayerMovementState debugMovementState;

        private PlayerInputReader inputReader;
        private PlayerMotor motor;
        private FlightPower flightPower;

        private bool isFlying;

        private void Awake()
        {
            inputReader = GetComponent<PlayerInputReader>();
            motor = GetComponent<PlayerMotor>();
            flightPower = GetComponent<FlightPower>();

            MovementState = PlayerMovementState.Grounded;
        }

        private void Update()
        {
            if (cameraTransform == null)
            {
                return;
            }

            HandleCameraLook();
            HandleFlightToggle();

            if (isFlying)
            {
                HandleFlight();
            }
            else
            {
                HandleGroundMovement();
            }

            UpdateGroundState();
            debugMovementState = MovementState;
        }

        private void HandleGroundMovement()
        {
            if (inputReader.JumpPressed)
            {
                MovementState = PlayerMovementState.Jumping;
            }

            motor.Move(
                inputReader.MoveInput,
                inputReader.SprintHeld,
                inputReader.JumpPressed,
                cameraTransform
            );
        }

        private void HandleFlightToggle()
        {
            if (!inputReader.FlightPressed)
            {
                return;
            }

            isFlying = !isFlying;

            if (isFlying)
            {
                MovementState = PlayerMovementState.Flying;
                flightPower.Activate();
            }
            else
            {
                MovementState = PlayerMovementState.Falling;
                flightPower.Deactivate();
            }
        }

        private void HandleFlight()
        {
            float verticalInput = 0f;

            if (inputReader.AscendHeld)
            {
                verticalInput += 1f;
            }

            if (inputReader.DescendHeld)
            {
                verticalInput -= 1f;
            }

            flightPower.HandleFlight(
                inputReader.MoveInput,
                inputReader.SprintHeld,
                verticalInput,
                cameraTransform,
                Time.deltaTime
            );
        }

        private void HandleCameraLook()
        {
            Vector2 lookInput = inputReader.LookInput;

            if (lookInput.sqrMagnitude < 0.001f)
            {
                return;
            }

            float yaw = lookInput.x * 0.1f;
            float pitch = lookInput.y * 0.1f;

            transform.Rotate(
                Vector3.up,
                yaw,
                Space.World
            );
        }
        private void UpdateGroundState()
        {
            if (isFlying)
            {
                return;
            }

            CharacterController controller =
                GetComponent<CharacterController>();

            if (controller.isGrounded)
            {
                MovementState = PlayerMovementState.Grounded;
                return;
            }

            if (MovementState == PlayerMovementState.Jumping)
            {
                MovementState = PlayerMovementState.Falling;
            }
        }
    }
}