using Game.Combat;
using Game.Enemies;
using Game.Player;
using NUnit.Framework;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace Game.Tests.EditMode
{
    public sealed class SpecialPowerStateTests
    {
        [Test]
        public void RejectedLaunchesDoNotSpendOrProgress()
        {
            var powers = new SpecialPowerState(new SpecialPowerSettings());
            Assert.That(powers.NextRequiredPower, Is.EqualTo(SpecialPower.Pistol));
            Assert.That(powers.TryCommitLaunch(SpecialPower.Bazooka, 10d), Is.False);
            Assert.That(powers.TryCommitLaunch(SpecialPower.GatlingGun, 10d), Is.False);
            Assert.That(powers.EnergyAt(10d), Is.EqualTo(100f));

            Assert.That(powers.TryCommitLaunch(SpecialPower.Pistol, 10d), Is.True);
            Assert.That(powers.TryCommitLaunch(SpecialPower.Pistol, 12d), Is.False);
            Assert.That(powers.NextRequiredPower, Is.EqualTo(SpecialPower.GatlingGun));
            Assert.That(powers.TryCommitLaunch(SpecialPower.Bazooka, 12d), Is.False);
            Assert.That(powers.EnergyAt(12d), Is.EqualTo(89f));
            Assert.That(powers.TryCommitLaunch(SpecialPower.GatlingGun, 12d), Is.True);
            Assert.That(powers.NextRequiredPower, Is.EqualTo(SpecialPower.Bazooka));
            Assert.That(powers.TryCommitLaunch(SpecialPower.Bazooka, 12d), Is.True);
            Assert.That(powers.NextRequiredPower, Is.Null);
            Assert.That(powers.EnergyAt(12d), Is.EqualTo(4f));
        }

        [Test]
        public void RegenerationStartsAfterTheLastSuccessfulSpendAndCapsAtMaximum()
        {
            var powers = new SpecialPowerState(new SpecialPowerSettings());
            Assert.That(powers.TryCommitLaunch(SpecialPower.Pistol, 5d), Is.True);
            Assert.That(powers.EnergyAt(6.25d), Is.EqualTo(80f));
            Assert.That(powers.TryCommitLaunch(SpecialPower.Bazooka, 6.5d), Is.False);
            Assert.That(powers.EnergyAt(7.25d), Is.EqualTo(92f));
            Assert.That(powers.EnergyAt(600d), Is.EqualTo(100f));
        }

        [Test]
        public void EachTechniqueHasAnIndependentCooldownAfterTheFirstBazooka()
        {
            var settings = new SpecialPowerSettings
            {
                pistol = new SpecialPowerCost(0f, 2f),
                gatlingGun = new SpecialPowerCost(0f, 4f),
                bazooka = new SpecialPowerCost(0f, 6f)
            };
            var powers = new SpecialPowerState(settings);
            Assert.That(powers.TryCommitLaunch(SpecialPower.Pistol, 10d), Is.True);
            Assert.That(powers.TryCommitLaunch(SpecialPower.GatlingGun, 10d), Is.True);
            Assert.That(powers.TryCommitLaunch(SpecialPower.Bazooka, 10d), Is.True);

            Assert.That(powers.TryCommitLaunch(SpecialPower.Pistol, 11.99d), Is.False);
            Assert.That(powers.TryCommitLaunch(SpecialPower.Pistol, 12d), Is.True);
            Assert.That(powers.Inspect(SpecialPower.GatlingGun, 12d).CooldownRemaining, Is.EqualTo(2d));
            Assert.That(powers.Inspect(SpecialPower.Bazooka, 12d).CooldownRemaining, Is.EqualTo(4d));
            Assert.That(powers.TryCommitLaunch(SpecialPower.Bazooka, 16d), Is.True);
            Assert.That(powers.TryCommitLaunch(SpecialPower.GatlingGun, 16d), Is.True);
        }

        [Test]
        public void UnfundedBazookaWaitsForEnergyRatherThanAdvancingProgression()
        {
            var powers = new SpecialPowerState(new SpecialPowerSettings());
            Assert.That(powers.TryCommitLaunch(SpecialPower.Pistol, 5d), Is.True);
            Assert.That(powers.TryCommitLaunch(SpecialPower.GatlingGun, 5d), Is.True);
            Assert.That(powers.Inspect(SpecialPower.Bazooka, 5d).EnergyShortfall, Is.EqualTo(5f));
            Assert.That(powers.TryCommitLaunch(SpecialPower.Bazooka, 5d), Is.False);
            Assert.That(powers.TryCommitLaunch(SpecialPower.Bazooka, 7d), Is.True);
            Assert.That(powers.NextRequiredPower, Is.Null);
        }

        [Test]
        public void FinisherFundingCoversOnlyTheNextRequirementOrBazookaAndNeverSkipsCooldown()
        {
            var settings = new SpecialPowerSettings
            {
                maximumEnergy = 1f,
                recoveryPerSecond = 0.01f,
                pistol = new SpecialPowerCost(1f, 2f),
                gatlingGun = new SpecialPowerCost(1f, 4f),
                bazooka = new SpecialPowerCost(1f, 6f)
            };
            var powers = new SpecialPowerState(settings);
            Assert.That(powers.TryCommitLaunch(SpecialPower.Pistol, 10d, true), Is.True);
            Assert.That(powers.EnergyAt(10d), Is.Zero);
            Assert.That(powers.TryCommitLaunch(SpecialPower.Bazooka, 10d, true), Is.False);
            Assert.That(powers.Inspect(SpecialPower.GatlingGun, 10d, true).UsesFinisherFunding, Is.True);
            Assert.That(powers.TryCommitLaunch(SpecialPower.GatlingGun, 10d, true), Is.True);
            Assert.That(powers.TryCommitLaunch(SpecialPower.Bazooka, 10d, true), Is.True);
            Assert.That(powers.TryCommitLaunch(SpecialPower.Bazooka, 15.99d, true), Is.False);
            Assert.That(powers.TryCommitLaunch(SpecialPower.Pistol, 16d, true), Is.False);
            Assert.That(powers.TryCommitLaunch(SpecialPower.GatlingGun, 16d, true), Is.False);
            Assert.That(powers.TryCommitLaunch(SpecialPower.Bazooka, 16d, true), Is.True);
            Assert.That(powers.EnergyAt(16d), Is.Zero);
        }

        [Test]
        public void RunProgressSharesTheSameStateButNewRunStartsFresh()
        {
            var runProgress = new RunProgress();
            var powers = runProgress.GetOrCreateSpecialPowers(new SpecialPowerSettings());
            Assert.That(powers.TryCommitLaunch(SpecialPower.Pistol, 20d), Is.True);
            runProgress.CompleteWave("prueba");

            var sameRun = runProgress.GetOrCreateSpecialPowers(new SpecialPowerSettings());
            Assert.That(sameRun, Is.SameAs(powers));
            Assert.That(sameRun.NextRequiredPower, Is.EqualTo(SpecialPower.GatlingGun));
            Assert.That(sameRun.EnergyAt(20d), Is.EqualTo(80f));

            var newRun = new RunProgress().GetOrCreateSpecialPowers(new SpecialPowerSettings());
            Assert.That(newRun, Is.Not.SameAs(powers));
            Assert.That(newRun.NextRequiredPower, Is.EqualTo(SpecialPower.Pistol));
            Assert.That(newRun.EnergyAt(20d), Is.EqualTo(100f));
        }

        [Test]
        public void SpecialPowerAndFundingComponentsAreWiredInTheIsolatedPreview()
        {
            const string preview = "Assets/_Game/Scenes/AlvidaCombatPreview.unity";
            Assert.That(EditorBuildSettings.scenes.Any(scene => scene.path == preview), Is.False);
            var scene = EditorSceneManager.OpenPreviewScene(preview);
            try
            {
                var boss = scene.GetRootGameObjects().Select(root => root.GetComponent<AlvidaBoss>())
                    .Single(component => component != null);
                var luffy = boss.GetComponent<AlvidaCombat>().Target;
                var powers = luffy.GetComponent<LuffySpecialPowers>();
                Assert.That(powers, Is.Not.Null);
                Assert.That(luffy.GetComponent<PrototypeRun>(), Is.Not.Null);
                Assert.That(luffy.GetComponent<SpecialPowersPreview>(), Is.Not.Null);
                var funding = new SerializedObject(luffy.GetComponent<AlvidaFinisherFunding>());
                Assert.That(funding.FindProperty("boss").objectReferenceValue, Is.SameAs(boss));
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }
    }
}
