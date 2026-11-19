using System.Linq;
using NUnit.Framework;
using UnityEngine.InputSystem;

namespace Game.Tests.EditMode
{
    public class LuffyInputConfigurationTests
    {
        [TestCase("<Keyboard>/s")]
        [TestCase("<Keyboard>/downArrow")]
        public void CrouchHasExpectedKeyboardBinding(string path)
        {
            var action = InputSystem.actions.FindAction("Player/Crouch", throwIfNotFound: true);
            Assert.That(action.type, Is.EqualTo(InputActionType.Button));
            Assert.That(action.expectedControlType, Is.EqualTo("Button"));
            Assert.That(action.bindings.Any(binding =>
                !binding.isComposite && !binding.isPartOfComposite && binding.path == path), Is.True);
        }
    }
}
