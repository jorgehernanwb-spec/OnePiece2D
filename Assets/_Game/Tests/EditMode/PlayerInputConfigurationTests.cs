using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine.InputSystem;

namespace Game.Tests.EditMode
{
    public class PlayerInputConfigurationTests
    {
        [TestCase("Move", InputActionType.Value, "Vector2", true)]
        [TestCase("Jump", InputActionType.Button, "Button", false)]
        public void PlayerActionHasExpectedConfiguration(
            string name, InputActionType type, string controlType, bool initialStateCheck)
        {
            var action = GetPlayerAction(name);
            Assert.That(action.type, Is.EqualTo(type));
            Assert.That(action.expectedControlType, Is.EqualTo(controlType));
            Assert.That(action.wantsInitialStateCheck, Is.EqualTo(initialStateCheck));
            Assert.That(action.interactions, Is.Null.Or.Empty);
            Assert.That(action.processors, Is.Null.Or.Empty);
        }

        [TestCase("Move", "<Gamepad>/leftStick", "Gamepad")]
        [TestCase("Jump", "<Keyboard>/space", "Keyboard&Mouse")]
        [TestCase("Jump", "<Gamepad>/buttonSouth", "Gamepad")]
        public void PlayerActionHasDirectBinding(string name, string path, string group)
        {
            Assert.That(GetPlayerAction(name).bindings.Any(binding =>
                !binding.isComposite && !binding.isPartOfComposite && Matches(binding, path, group)),
                Is.True, $"Missing direct binding {path} in {group} for Player/{name}.");
        }

        [TestCase("up", "<Keyboard>/w")]
        [TestCase("up", "<Keyboard>/upArrow")]
        [TestCase("down", "<Keyboard>/s")]
        [TestCase("down", "<Keyboard>/downArrow")]
        [TestCase("left", "<Keyboard>/a")]
        [TestCase("left", "<Keyboard>/leftArrow")]
        [TestCase("right", "<Keyboard>/d")]
        [TestCase("right", "<Keyboard>/rightArrow")]
        public void MoveHasDirectionalKeyboardBinding(string direction, string path)
        {
            var bindings = GetPlayerAction("Move").bindings;
            var isVectorComposite = false;
            foreach (var binding in bindings)
            {
                if (!binding.isPartOfComposite)
                {
                    var compositeName = binding.path?.Split('(')[0];
                    isVectorComposite = binding.isComposite
                        && (EqualsIgnoringCase(compositeName, "Dpad")
                            || EqualsIgnoringCase(compositeName, "2DVector"));
                }
                else if (isVectorComposite && EqualsIgnoringCase(binding.name, direction)
                         && Matches(binding, path, "Keyboard&Mouse"))
                {
                    return;
                }
            }

            Assert.Fail($"Missing {path} for direction {direction} in the Player/Move vector composite.");
        }

        private static InputAction GetPlayerAction(string name)
        {
            var asset = InputSystem.actions;
            Assert.That(asset, Is.Not.Null, "Assign the project-wide Input Actions asset.");
            return asset.FindAction($"Player/{name}", throwIfNotFound: true);
        }

        private static bool Matches(InputBinding binding, string path, string group)
        {
            return EqualsIgnoringCase(binding.path, path)
                && binding.groups?.Split(';').Any(value => EqualsIgnoringCase(value, group)) == true;
        }

        private static bool EqualsIgnoringCase(string left, string right)
        {
            return string.Equals(left, right, StringComparison.OrdinalIgnoreCase);
        }
    }
}
