using Game.Player;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public class LuffyHatTests
    {
        [Test]
        public void LatestAttackRestartsWaitAndIncompatiblePosturesDeferFitting()
        {
            var player = new GameObject("Hat timing test");
            try
            {
                var hat = player.AddComponent<LuffyHat>();
                hat.NotifyAttack(1);
                hat.Tick(3.49, compatible: true);
                Assert.That(hat.Phase, Is.EqualTo(HatPhase.Combat));

                hat.NotifyAttack(3);
                hat.Tick(5.5, compatible: false);
                Assert.That(hat.Phase, Is.EqualTo(HatPhase.Combat));
                hat.Tick(6, compatible: true);
                Assert.That(hat.Phase, Is.EqualTo(HatPhase.PuttingOn));
                hat.Tick(6.49, compatible: true);
                Assert.That(hat.Phase, Is.EqualTo(HatPhase.PuttingOn));
                hat.Tick(6.5, compatible: true);
                Assert.That(hat.Phase, Is.EqualTo(HatPhase.Exploration));
            }
            finally
            {
                Object.DestroyImmediate(player);
            }
        }

        [Test]
        public void AttackingDuringFittingImmediatelyReturnsToCombat()
        {
            var player = new GameObject("Hat interruption test");
            try
            {
                var hat = player.AddComponent<LuffyHat>();
                hat.NotifyAttack(1);
                hat.Tick(3.5, compatible: true);
                Assert.That(hat.Phase, Is.EqualTo(HatPhase.PuttingOn));
                hat.NotifyAttack(4);
                Assert.That(hat.Phase, Is.EqualTo(HatPhase.Combat));
                hat.Tick(6.49, compatible: true);
                Assert.That(hat.Phase, Is.EqualTo(HatPhase.Combat));
            }
            finally
            {
                Object.DestroyImmediate(player);
            }
        }
    }
}
