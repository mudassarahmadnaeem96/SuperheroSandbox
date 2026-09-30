using UnityEngine;

namespace Superhero.Player
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerMotor : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float walkSpeed = 5f;
        [SerializeField] private float sprintSpeed = 8f;
        [SerializeField] private float rotationSpeed = 12f;

        [Header("Jump")]
        [SerializeField] private float jumpHeight = 1.5f;

        [Header("Gravity")]
        [SerializeField] private float gravity = -9.81f;

        private CharacterController characterController;
        private float verticalVelocity;

        public void Move(
            Vector2 input,
            bool sprint,
            bool jump,
            Transform cameraTransform)
        {
            Vector3 movement = GetCameraRelativeMovement(input, cameraTransform);

            float speed = sprint ? sprintSpeed : walkSpeed;

            MoveCharacter(movement, speed);
            RotateCharacter(movement);
            ApplyVerticalMovement(jump);
        }

        private Vector3 GetCameraRelativeMovement(
            Vector2 input,
            Transform cameraTransform)
        {
            Vector3 forward = cameraTransform.forward;
            Vector3 right = cameraTransform.right;

            forward.y = 0f;
            right.y = 0f;

            forward.Normalize();
            right.Normalize();

            Vector3 movement =
                forward * input.y +
                right * input.x;

            return Vector3.ClampMagnitude(movement, 1f);
        }

        private void MoveCharacter(Vector3 movement, float speed)
        {
            Vector3 horizontalMovement = movement * speed;

            Vector3 velocity = new Vector3(
                horizontalMovement.x,
                verticalVelocity,
                horizontalMovement.z
            );

            characterController.Move(
                velocity * Time.deltaTime
            );
        }

        private void RotateCharacter(Vector3 movement)
        {
            if (movement.sqrMagnitude < 0.001f)
            {
                return;
            }

            Quaternion targetRotation =
                Quaternion.LookRotation(movement);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        private void ApplyVerticalMovement(bool jump)
        {
            if (characterController.isGrounded)
            {
                if (verticalVelocity < 0f)
                {
                    verticalVelocity = -2f;
                }

                if (jump)
                {
                    verticalVelocity =
                        Mathf.Sqrt(jumpHeight * -2f * gravity);
                }
            }

            verticalVelocity += gravity * Time.deltaTime;
        }

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
        }
    }
}