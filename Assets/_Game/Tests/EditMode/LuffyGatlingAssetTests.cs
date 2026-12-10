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
    public sealed class LuffyGatlingAssetTests
    {
        [TestCase("Gatling")]
        [TestCase("Bazooka")]
        public void PreviewBindsAllSpritesInTheAuthoredOrder(string preview)
        {
            var scene = EditorSceneManager.OpenPreviewScene($"Assets/_Game/Scenes/{preview}CombatPreview.unity");
            try
            {
                var component = scene.GetRootGameObjects()
                    .SelectMany(root => root.GetComponents<LuffyGatlingPresentation>()).Single();
                var serialized = new SerializedObject(component);
                Check("preparation", "Bodies/Gatling_Body_Prepare");
                Check("leftLead", "Bodies/Gatling_Body_LeftLead");
                Check("rightLead", "Bodies/Gatling_Body_RightLead");
                Check("recovery", "Bodies/Gatling_Body_Recover");
                Check("leftFist", "LeftFist/Gatling_Left_Fist");
                Check("rightFist", "RightFist/Gatling_Right_Fist");
                CheckArms("leftArms", "Left");
                CheckArms("rightArms", "Right");

                void Check(string property, string path) => CheckSprite(serialized.FindProperty(property), path);

                void CheckArms(string property, string side)
                {
                    var list = serialized.FindProperty(property);
                    string[] poses = { "Ready", "Short", "Medium", "Long", "Relay", "Retract" };
                    Assert.That(list.arraySize, Is.EqualTo(poses.Length));
                    for (int i = 0; i < poses.Length; i++)
                        CheckSprite(list.GetArrayElementAtIndex(i), $"{side}Arm/Gatling_{side}_{poses[i]}");
                }

                void CheckSprite(SerializedProperty property, string path)
                {
                    var sprite = property.objectReferenceValue as Sprite;
                    Assert.That(sprite, Is.Not.Null, property.propertyPath);
                    Assert.That(AssetDatabase.GetAssetPath(sprite),
                        Is.EqualTo($"Assets/_Game/Art/Characters/Luffy/Specials/Gatling/{path}.png"));
                    Assert.That(sprite.pixelsPerUnit, Is.EqualTo(192f));
                    Assert.That(sprite.texture.filterMode, Is.EqualTo(FilterMode.Point));
                }
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        [Test]
        public void PreviewContainsBothRealTechniquesAndAllPracticeActors()
        {
            const string path = "Assets/_Game/Scenes/GatlingCombatPreview.unity";
            Assert.That(EditorBuildSettings.scenes.Any(scene => scene.path == path), Is.False);
            var scene = EditorSceneManager.OpenPreviewScene(path);
            try
            {
                var roots = scene.GetRootGameObjects();
                var gatling = roots.Select(root => root.GetComponent<LuffyGatlingGun>()).Single(item => item != null);
                Assert.That(gatling.LaunchBinding, Is.EqualTo("<Keyboard>/i"));
                Assert.That(gatling.GetComponent<LuffyPistol>().LaunchBinding, Is.EqualTo("<Keyboard>/l"));
                Assert.That(gatling.GetComponent<GatlingPreview>(), Is.Not.Null);
                Assert.That(gatling.PunchCount, Is.EqualTo(8));
                Assert.That(roots.Count(root => root.GetComponent<TrainingTarget>() != null), Is.EqualTo(1));
                Assert.That(roots.Count(root => root.GetComponent<AlvidaBoss>() != null), Is.EqualTo(1));
                Assert.That(roots.Count(root => root.GetComponent<CobyObserver>() != null), Is.EqualTo(1));
                var panel = new SerializedObject(gatling.GetComponent<SpecialPowersPreview>());
                Assert.That(panel.FindProperty("showTestSpending").boolValue, Is.False);
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void AlternatingArmsKeepTheirConfiguredReachAndRemainForward(int facing)
        {
            var profile = new GatlingProfile();
            Assert.That(profile.IsValid, Is.True);
            Assert.That(profile.maximumReach, Is.LessThan(new PistolProfile().maximumReach));
            Assert.That(profile.punches * profile.damage, Is.EqualTo(40f));
            Assert.That(GatlingProfile.ArmForPunch(1), Is.EqualTo(GatlingArm.Left));
            Assert.That(GatlingProfile.ArmForPunch(2), Is.EqualTo(GatlingArm.Right));
            Vector2 origin = new(2f, 1f);
            Rect first = profile.ImpactArea(origin, facing, 1);
            Rect second = profile.ImpactArea(origin, facing, 2);
            Assert.That(first.center.x, Is.EqualTo(origin.x + 1.1f * facing).Within(0.001f));
            Assert.That(first.width, Is.EqualTo(1.5f).Within(0.001f));
            Assert.That(first.center.y - second.center.y, Is.EqualTo(0.16f).Within(0.001f));
            Assert.That(first.Contains(origin), Is.False);
        }
    }
}
