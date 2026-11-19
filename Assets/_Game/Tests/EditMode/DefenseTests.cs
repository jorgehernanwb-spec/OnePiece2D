using System.Linq;
using Game.Combat;
using NUnit.Framework;
using UnityEngine.InputSystem;

namespace Game.Tests.EditMode
{
    public class DefenseTests
    {
        [Test]
        public void ResistanceIsSpentOnImpactAndRecoversAfterRelease()
        {
            var meter = new GuardMeter(100f);
            meter.Tick(5, 5, true, 1, 20);
            Assert.That(meter.Value, Is.EqualTo(100f));
            Assert.That(meter.Spend(25, 5, 1), Is.True);
            meter.Tick(5.9, 0.5f, false, 1, 20);
            Assert.That(meter.Value, Is.EqualTo(75f));
            meter.Tick(6.5, 0.5f, false, 1, 20);
            Assert.That(meter.Value, Is.EqualTo(85f));
            meter.Tick(10, 3f, false, 1, 20);
            Assert.That(meter.Value, Is.EqualTo(100f));
        }

        [Test]
        public void InsufficientStaminaBreaksWithoutPayingForAReflection()
        {
            var meter = new GuardMeter(25f);
            Assert.That(meter.Spend(30, 1, 1), Is.False);
            Assert.That(meter.Value, Is.Zero);
            Assert.That(meter.IsBroken(1.99), Is.True);
            meter.Tick(1.8, 0.5f, false, 1, 20);
            Assert.That(meter.Value, Is.Zero);
            meter.Tick(2.1, 0.1f, false, 1, 20);
            Assert.That(meter.CanGuard(2.1), Is.True);
        }

        [TestCase("<Keyboard>/leftShift")]
        [TestCase("<Keyboard>/rightShift")]
        public void GuardUsesBothShiftKeys(string binding)
        {
            var action = InputSystem.actions.FindAction("Player/Guard", true);
            Assert.That(action.type, Is.EqualTo(InputActionType.Button));
            Assert.That(action.bindings.Any(candidate => candidate.path == binding), Is.True);
        }
    }
}
