using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Player
{
    public sealed class LuffyInput : MonoBehaviour
    {
        private InputAction move;
        private InputAction jump;
        private InputAction crouch;
        private bool jumpRequested;

        public float Horizontal => move.ReadValue<Vector2>().x;
        public bool CrouchHeld => crouch.IsPressed();

        private void OnEnable()
        {
            var actions = InputSystem.actions;
            move = actions.FindAction("Player/Move", throwIfNotFound: true);
            jump = actions.FindAction("Player/Jump", throwIfNotFound: true);
            crouch = actions.FindAction("Player/Crouch", throwIfNotFound: true);
            jump.performed += RequestJump;
        }

        private void OnDisable()
        {
            jump.performed -= RequestJump;
            jumpRequested = false;
        }

        public bool ConsumeJump()
        {
            bool requested = jumpRequested;
            jumpRequested = false;
            return requested;
        }

        private void RequestJump(InputAction.CallbackContext context)
        {
            if (!ShipMenus.IsPaused)
                jumpRequested = true;
        }
    }
}
