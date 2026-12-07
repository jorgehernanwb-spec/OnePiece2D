using System.Linq;
using Game.Combat;
using Game.Enemies;
using Game.Player;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class LuffyBazookaAssetTests
    {
        [Test]
        public void IsolatedSceneConnectsAllThreeTechniquesAndRealFinisherFunding()
        {
            const string path = "Assets/_Game/Scenes/BazookaCombatPreview.unity";
            Assert.That(EditorBuildSettings.scenes.Any(scene => scene.path == path), Is.False);
            var preview = EditorSceneManager.OpenPreviewScene(path);
            try
            {
                var roots = preview.GetRootGameObjects();
                var bazooka = roots.Select(root => root.GetComponent<LuffyBazooka>()).Single(value => value != null);
                var boss = roots.Select(root => root.GetComponent<AlvidaBoss>()).Single(value => value != null);
                Assert.That(bazooka.LaunchBinding, Is.EqualTo("<Keyboard>/u"));
                Assert.That(bazooka.GetComponent<LuffyPistol>().LaunchBinding, Is.EqualTo("<Keyboard>/l"));
                Assert.That(bazooka.GetComponent<LuffyGatlingGun>().LaunchBinding, Is.EqualTo("<Keyboard>/i"));
                Assert.That(bazooka.GetComponent<BazookaPreview>(), Is.Not.Null);
                var funding = new SerializedObject(bazooka.GetComponent<AlvidaFinisherFunding>());
                Assert.That(funding.FindProperty("boss").objectReferenceValue, Is.SameAs(boss));
                var panel = new SerializedObject(bazooka.GetComponent<SpecialPowersPreview>());
                Assert.That(panel.FindProperty("showTestSpending").boolValue, Is.False);
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(preview);
            }
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void GrowingRangeMirrorsWithoutSpillingBehindOrBeyondItsLimit(int facing)
        {
            var profile = new BazookaProfile();
            Vector2 shoulder = new(2f, 1f);
            Assert.That(profile.IsValid, Is.True);
            float drawnBack = profile.FistReach(BazookaPhase.Preparation, 1f);
            Assert.That(drawnBack, Is.LessThan(0f));
            Assert.That(profile.FistReach(BazookaPhase.Extension, 0f), Is.EqualTo(drawnBack).Within(0.001f));
            Assert.That(profile.ImpactArea(shoulder, facing, drawnBack).width, Is.Zero);
            Rect partial = profile.ImpactArea(shoulder, facing, 1.2f);
            Rect full = profile.ImpactArea(shoulder, facing, 8f);
            Assert.That(partial.width, Is.LessThan(full.width));
            Assert.That(full.width, Is.EqualTo(2.55f).Within(0.001f));
            Assert.That(facing > 0 ? full.xMax : full.xMin, Is.EqualTo(shoulder.x + facing * 3f));
            Assert.That(full.Contains(shoulder), Is.False);
        }
    }
}
