using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Combat
{
    public sealed class LuffyAttackInput : MonoBehaviour
    {
        private InputAction punch;
        private InputAction kick;

        public event Action<AttackButton> Pressed;

        private void OnEnable()
        {
            punch = InputSystem.actions.FindAction("Player/Attack", throwIfNotFound: true);
            kick = InputSystem.actions.FindAction("Player/Kick", throwIfNotFound: true);
            punch.performed += Punch;
            kick.performed += Kick;
        }

        private void OnDisable()
        {
            punch.performed -= Punch;
            kick.performed -= Kick;
        }

        private void Punch(InputAction.CallbackContext context) => Send(AttackButton.Punch);
        private void Kick(InputAction.CallbackContext context) => Send(AttackButton.Kick);

        private void Send(AttackButton button)
        {
            if (!ShipMenus.IsPaused)
                Pressed?.Invoke(button);
        }
    }
}
