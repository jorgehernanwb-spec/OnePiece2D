using System.Linq;
using Game.Combat;
using Game.Enemies;
using Game.Npc;
using Game.Player;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class LuffyPistolAssetTests
    {
        [TestCase("Pistol")]
        [TestCase("Gatling")]
        [TestCase("Bazooka")]
        public void PreviewBindsTheOrderedPistolLayers(string preview)
        {
            var scene = EditorSceneManager.OpenPreviewScene($"Assets/_Game/Scenes/{preview}CombatPreview.unity");
            try
            {
                var layers = scene.GetRootGameObjects().Select(root => root.GetComponent<LuffyPistolPresentation>())
                    .Single(value => value != null);
                var serialized = new SerializedObject(layers);
                Check("bodies", "Cuerpo", 1, 9, new Vector2(320, 384), new Vector2(160, 30));
                Check("arms", "Brazo", 3, 6, new Vector2(672, 64), new Vector2(12, 32));
                Check("fists", "Puno", 3, 6, new Vector2(64, 64), new Vector2(32, 32));

                void Check(string property, string suffix, int first, int count, Vector2 size, Vector2 pivot)
                {
                    var list = serialized.FindProperty(property);
                    Assert.That(list.arraySize, Is.EqualTo(count));
                    for (int i = 0; i < count; i++)
                    {
                        var sprite = (Sprite)list.GetArrayElementAtIndex(i).objectReferenceValue;
                        Assert.That(sprite, Is.Not.Null);
                        Assert.That(sprite.name, Is.EqualTo($"Pistol_{i + first:00}_{suffix}"));
                        Assert.That(sprite.rect.size, Is.EqualTo(size));
                        Assert.That(Vector2.Distance(sprite.pivot, pivot), Is.LessThan(0.01f));
                        Assert.That(sprite.pixelsPerUnit, Is.EqualTo(192f));
                        Assert.That(sprite.texture.filterMode, Is.EqualTo(FilterMode.Point));
                    }
                }
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        [Test]
        public void PreviewWiresPistolAndTheRealTargetsWithoutDebugSpending()
        {
            const string path = "Assets/_Game/Scenes/PistolCombatPreview.unity";
            Assert.That(EditorBuildSettings.scenes.Any(scene => scene.path == path), Is.False);
            var scene = EditorSceneManager.OpenPreviewScene(path);
            try
            {
                var roots = scene.GetRootGameObjects();
                var pistol = roots.Select(root => root.GetComponent<LuffyPistol>()).Single(value => value != null);
                Assert.That(pistol.LaunchBinding, Is.EqualTo("<Keyboard>/l"));
                Assert.That(pistol.GetComponent<PistolPreview>(), Is.Not.Null);
                Assert.That(pistol.GetComponent<LuffySpecialPowers>(), Is.Not.Null);
                Assert.That(roots.Count(root => root.GetComponent<TrainingTarget>() != null), Is.EqualTo(1));
                Assert.That(roots.Count(root => root.GetComponent<AlvidaBoss>() != null), Is.EqualTo(1));
                Assert.That(roots.Count(root => root.GetComponent<CobyObserver>() != null), Is.EqualTo(1));
                var panel = new SerializedObject(pistol.GetComponent<SpecialPowersPreview>());
                Assert.That(panel.FindProperty("showTestSpending").boolValue, Is.False);
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        [Test]
        public void TrajectoryJoinsTheFivePhasesWithoutSnappingTheFist()
        {
            var profile = new PistolProfile();
            Assert.That(profile.IsValid, Is.True);
            Assert.That(profile.FistReach(PistolPhase.Preparation, 1f), Is.LessThan(profile.restingReach));
            Assert.That(profile.FistReach(PistolPhase.Preparation, 1f),
                Is.EqualTo(profile.FistReach(PistolPhase.Extension, 0f)));
            Assert.That(profile.FistReach(PistolPhase.Extension, 1f),
                Is.EqualTo(profile.FistReach(PistolPhase.Impact, 0f)));
            Assert.That(profile.FistReach(PistolPhase.Impact, 1f),
                Is.EqualTo(profile.FistReach(PistolPhase.Retraction, 0f)));
            Assert.That(profile.FistReach(PistolPhase.Retraction, 1f),
                Is.EqualTo(profile.FistReach(PistolPhase.Recovery, 0f)).Within(0.001f));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void ConfiguredImpactAreaMirrorsAndNeverExtendsBehindShoulder(int facing)
        {
            var profile = new PistolProfile { maximumReach = 4f, restingReach = 0.5f, hitHeight = 0.8f };
            var shoulder = new Vector2(2f, 3f);
            Rect area = profile.ImpactArea(shoulder, facing);
            Assert.That(area.width, Is.EqualTo(3.5f));
            Assert.That(area.center.x, Is.EqualTo(shoulder.x + 2.25f * facing));
            Assert.That(area.center.y, Is.EqualTo(shoulder.y));
            Assert.That(area.height, Is.EqualTo(0.8f).Within(0.001f));
            Assert.That(area.Contains(shoulder), Is.False);
        }
    }
}
