using System.IO;
using System.Linq;
using Game.Combat;
using Game.Enemies;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class BrawlerAssetTests
    {
        private const string Root = "Assets/_Game";
        private static GameObject Prefab =>
            AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Prefabs/PirateBrawler.prefab");

        [Test]
        public void PrefabUsesTankHealthAndSharedCombatComponents()
        {
            var prefab = Prefab;
            Assert.That(prefab, Is.Not.Null);
            var sword = AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Prefabs/PirateSwordsman.prefab");
            var brawler = new SerializedObject(prefab.GetComponent<PirateBrawler>());
            var motor = new SerializedObject(prefab.GetComponent<SwordsmanMotor>());
            var swordMotor = new SerializedObject(sword.GetComponent<SwordsmanMotor>());
            var swordAttack = new SerializedObject(sword.GetComponent<SwordsmanSword>()).FindProperty("horizontal");

            Assert.That(prefab.GetComponent<PirateBrawler>().MaximumHealth,
                Is.EqualTo(320f));
            Assert.That(sword.GetComponent<PirateSwordsman>().MaximumHealth, Is.EqualTo(85f));
            Assert.That(motor.FindProperty("walkSpeed").floatValue,
                Is.EqualTo(swordMotor.FindProperty("walkSpeed").floatValue * 0.75f).Within(0.001f));
            Assert.That(brawler.FindProperty("punchA.damage").floatValue,
                Is.EqualTo(swordAttack.FindPropertyRelative("damage").floatValue * 1.25f));
            Assert.That(brawler.FindProperty("punchB.damage").floatValue,
                Is.EqualTo(swordAttack.FindPropertyRelative("damage").floatValue * 1.5f));
            Assert.That(prefab.transform.localScale, Is.EqualTo(Vector3.one));
            Assert.That(prefab.GetComponent<Rigidbody2D>().collisionDetectionMode, Is.EqualTo(CollisionDetectionMode2D.Continuous));
            Assert.That(prefab.GetComponent<AttackHitbox>(), Is.Not.Null);
            Assert.That(prefab.GetComponent<SwordsmanJumpPlanner>(), Is.Not.Null);
            Assert.That(prefab.GetComponent<SwordsmanSword>(), Is.Null);
        }

        [TestCase("Idle", 8)]
        [TestCase("Walk", 8)]
        [TestCase("PunchA", 6)]
        [TestCase("PunchB", 8)]
        [TestCase("Hit", 6)]
        [TestCase("Knockdown", 6)]
        [TestCase("GetUp", 6)]
        [TestCase("Death", 6)]
        [TestCase("Jump", 4)]
        [TestCase("Fall", 4)]
        [TestCase("Land", 4)]
        public void EveryImportedFrameIsAnimatedAndAlignedToTheHull(string name, int count)
        {
            var controller = Prefab.GetComponent<Animator>().runtimeAnimatorController;
            var clip = controller.animationClips.Single(c => c.name == name);
            var binding = AnimationUtility.GetObjectReferenceCurveBindings(clip).Single();
            var frames = AnimationUtility.GetObjectReferenceCurve(clip, binding).Select(key => key.value)
                .Cast<Sprite>().Distinct().ToArray();
            string folder = Root + "/Art/Characters/PirateBrawler/" + name + "/";
            Assert.That(frames.Count(sprite => AssetDatabase.GetAssetPath(sprite).StartsWith(folder)), Is.EqualTo(count));
            if (name != "GetUp" && name != "Death")
                Assert.That(frames, Has.Length.EqualTo(count));

            var hull = Prefab.GetComponent<BoxCollider2D>();
            float baseline = hull.offset.y - hull.size.y * 0.5f;
            var texture = new Texture2D(2, 2);
            try
            {
                foreach (var sprite in frames)
                {
                    string path = AssetDatabase.GetAssetPath(sprite);
                    Assert.That(path, Does.StartWith(Root + "/Art/Characters/PirateBrawler/"));
                    var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                    Assert.That(importer.spriteImportMode, Is.EqualTo(SpriteImportMode.Single), path);
                    Assert.That(importer.alphaIsTransparency, Is.True, path);
                    Assert.That(sprite.pivot.x, Is.EqualTo(256f).Within(0.01f), path);
                    Assert.That(sprite.pixelsPerUnit, Is.EqualTo(100f), path);
                    Assert.That(sprite.rect.size, Is.EqualTo(new Vector2(512, 384)), path);
                    Assert.That(texture.LoadImage(File.ReadAllBytes(path)), Is.True, path);
                    int bottom = System.Array.FindIndex(texture.GetPixels32(), pixel => pixel.a >= 48) / texture.width;
                    Assert.That((bottom - sprite.pivot.y) / sprite.pixelsPerUnit,
                        Is.EqualTo(baseline).Within(0.01f), path);
                }
            }
            finally
            {
                Object.DestroyImmediate(texture);
            }
        }

        [TestCase("GetUp", 0.32f, "GetUp_01,Knockdown_03,GetUp_02,GetUp_03,GetUp_04,GetUp_05,GetUp_06,Hit_04,Idle_01,Idle_01")]
        [TestCase("Death", 0.55f, "Hit_05,Death_01,Death_02,Death_03,Knockdown_02,GetUp_02,Death_04,Death_05,Death_06,Death_06")]
        public void RecoveryAndDefeatUseOnlyDrawnPosesInOrder(string name, float duration, string frames)
        {
            var clip = Prefab.GetComponent<Animator>().runtimeAnimatorController.animationClips.Single(c => c.name == name);
            var binding = AnimationUtility.GetObjectReferenceCurveBindings(clip).Single();
            var keys = AnimationUtility.GetObjectReferenceCurve(clip, binding);
            Assert.That(keys.Select(key => key.value.name), Is.EqualTo(frames.Split(',')));
            Assert.That(clip.length, Is.EqualTo(duration).Within(0.001f));
            Assert.That(AnimationUtility.GetCurveBindings(clip), Is.Empty, "The clip must not move or scale the object.");
        }

        [Test]
        public void AttackRecoveryAndWindupResistanceAreConfiguredOnTheBrawler()
        {
            var brawler = new SerializedObject(Prefab.GetComponent<PirateBrawler>());
            Assert.That(brawler.FindProperty("recoveryA").floatValue, Is.EqualTo(0.34f));
            Assert.That(brawler.FindProperty("recoveryB").floatValue, Is.EqualTo(0.53f));
            Assert.That(brawler.FindProperty("windupLightHitDamage").floatValue, Is.EqualTo(8f));
        }

        [TestCase("PunchA", "punchA", 0.28f, 0.40f, "PunchA_04", "PunchA_05")]
        [TestCase("PunchB", "punchB", 0.45f, 0.67f, "PunchB_04", "PunchB_06")]
        public void ImpactBoundsCoincideWithTheDrawnPunch(string clipName, string field,
            float start, float end, string impactFrame, string releaseFrame)
        {
            var attack = new SerializedObject(Prefab.GetComponent<PirateBrawler>()).FindProperty(field);
            float duration = attack.FindPropertyRelative("duration").floatValue;
            Assert.That(duration * attack.FindPropertyRelative("impactStart").floatValue, Is.EqualTo(start).Within(0.001f));
            Assert.That(duration * attack.FindPropertyRelative("impactEnd").floatValue, Is.EqualTo(end).Within(0.001f));
            var clip = Prefab.GetComponent<Animator>().runtimeAnimatorController.animationClips.Single(c => c.name == clipName);
            var binding = AnimationUtility.GetObjectReferenceCurveBindings(clip).Single();
            var keys = AnimationUtility.GetObjectReferenceCurve(clip, binding);
            Assert.That(clip.length, Is.EqualTo(duration).Within(0.001f));
            Assert.That(keys.Single(key => key.value.name == impactFrame).time, Is.EqualTo(start).Within(0.001f));
            Assert.That(keys.Single(key => key.value.name == releaseFrame).time, Is.EqualTo(end).Within(0.001f));
        }
    }
}
