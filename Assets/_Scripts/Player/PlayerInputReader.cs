using UnityEngine;

namespace Superhero.Player
{
    public sealed class PlayerInputReader : MonoBehaviour
    {
        private PlayerInputActions inputActions;

        public Vector2 MoveInput { get; private set; }
        public Vector2 LookInput { get; private set; }

        public bool JumpPressed { get; private set; }
        public bool SprintHeld { get; private set; }
        public bool FlightPressed { get; private set; }

        public bool AscendHeld { get; private set; }
        public bool DescendHeld { get; private set; }
        private void Awake()
        {
            inputActions = new PlayerInputActions();
        }

        private void OnEnable()
        {
            inputActions.Player.Enable();
        }

        private void OnDisable()
        {
            inputActions.Player.Disable();
        }

        private void Update()
        {
            MoveInput = inputActions.Player.Move.ReadValue<Vector2>();
            LookInput = inputActions.Player.Look.ReadValue<Vector2>();

            JumpPressed = inputActions.Player.Jump.WasPressedThisFrame();
            SprintHeld = inputActions.Player.Sprint.IsPressed();
            FlightPressed = inputActions.Player.Flight.WasPressedThisFrame();

            AscendHeld = inputActions.Player.Ascend.IsPressed();
            DescendHeld = inputActions.Player.Descend.IsPressed();
        }
    }
}