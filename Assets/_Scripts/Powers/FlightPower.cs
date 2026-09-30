using UnityEngine;

namespace Superhero.Powers
{
    public sealed class FlightPower : Power
    {
        [Header("Flight Speed")]
        [SerializeField] private float flightSpeed = 15f;
        [SerializeField] private float sprintFlightSpeed = 30f;

        [Header("Vertical Speed")]
        [SerializeField] private float verticalSpeed = 12f;

        [Header("Acceleration")]
        [SerializeField] private float acceleration = 8f;
        [SerializeField] private float deceleration = 10f;

        private CharacterController characterController;
        private float currentSpeed;

        public float FlightSpeed => flightSpeed;

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
        }

        public void HandleFlight(
    Vector2 moveInput,
    bool sprint,
    float verticalInput,
    Transform cameraTransform,
    float deltaTime)
        {
            Vector3 forward = cameraTransform.forward;
            Vector3 right = cameraTransform.right;

            Vector3 horizontalMovement =
                forward * moveInput.y +
                right * moveInput.x;

            horizontalMovement.y = 0f;
            horizontalMovement =
                Vector3.ClampMagnitude(horizontalMovement, 1f);

            float targetSpeed =
                sprint ? sprintFlightSpeed : flightSpeed;

            if (horizontalMovement.sqrMagnitude > 0.001f)
            {
                currentSpeed = Mathf.MoveTowards(
                    currentSpeed,
                    targetSpeed,
                    acceleration * targetSpeed * deltaTime
                );
            }
            else
            {
                currentSpeed = Mathf.MoveTowards(
                    currentSpeed,
                    0f,
                    deceleration * targetSpeed * deltaTime
                );
            }

            Vector3 velocity =
                horizontalMovement * currentSpeed;

            velocity.y = verticalInput * verticalSpeed;

            characterController.Move(
                velocity * deltaTime
            );
        }
    }
}