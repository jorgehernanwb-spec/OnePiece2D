using Game.Combat;
using Game.Enemies;
using UnityEditor;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public class SwordsmanRulesTests
    {
        [Test]
        public void CombatRulesRejectSelfAndAlliesAndAcceptIndependentHazards()
        {
            var attacker = new GameObject("Pirate attacker");
            var other = new GameObject("Pirate ally");
            try
            {
                var source = attacker.AddComponent<TrainingPirate>();
                var ally = other.AddComponent<TrainingTarget>();
                Assert.That(CombatRules.CanAffect(CombatTeam.Pirate, source, source), Is.False);
                Assert.That(CombatRules.CanAffect(CombatTeam.Pirate, source, ally), Is.False);
                Assert.That(CombatRules.CanAffect(CombatTeam.Player, null, ally), Is.True);
                Assert.That(CombatRules.CanAffect(null, null, ally), Is.True);
                ally.enabled = false;
                Assert.That(CombatRules.CanAffect(null, null, ally), Is.False);
            }
            finally
            {
                Object.DestroyImmediate(attacker);
                Object.DestroyImmediate(other);
            }
        }

        [TestCase("Idle", 4)]
        [TestCase("Walk", 8)]
        [TestCase("SlashHorizontal", 6)]
        [TestCase("Fall", 4)]
        public void EveryVisibleBaselineMatchesThePrefabCollider(string group, int count)
        {
            const string root = "Assets/_Game";
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(root + "/Prefabs/PirateSwordsman.prefab");
            var hull = prefab.GetComponent<BoxCollider2D>();
            float bottom = hull.offset.y - hull.size.y * 0.5f;
            var folder = root + "/Art/Characters/PirateSwordsman/" + group;
            var paths = AssetDatabase.FindAssets("t:Texture2D", new[] { folder });
            Assert.That(paths, Has.Length.EqualTo(count));

            var texture = new Texture2D(2, 2);
            try
            {
                foreach (string guid in paths)
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                    Assert.That(texture.LoadImage(System.IO.File.ReadAllBytes(path)), Is.True);
                    int first = System.Array.FindIndex(texture.GetPixels32(), pixel => pixel.a >= 128);
                    float visibleBottom = (first / texture.width - sprite.pivot.y) / sprite.pixelsPerUnit;
                    Assert.That(visibleBottom, Is.EqualTo(bottom).Within(0.001f), path);
                    Assert.That(sprite.pixelsPerUnit, Is.EqualTo(206f), path);
                }
            }
            finally
            {
                Object.DestroyImmediate(texture);
            }
        }

        [Test]
        public void BallisticPlannerRejectsHeightsAboveApex()
        {
            Assert.That(SwordsmanJumpPlanner.DescendingTime(8.5f, 19.62f, 0.8f), Is.GreaterThan(0f));
            Assert.That(SwordsmanJumpPlanner.DescendingTime(8.5f, 19.62f, 2f), Is.Zero);
        }

        [Test]
        public void SwordImpactMatchesTheTwoActiveFramesOfThePrefabClip()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Game/Prefabs/PirateSwordsman.prefab");
            var config = new SerializedObject(prefab.GetComponent<SwordsmanSword>());
            var swing = config.FindProperty("horizontal");
            float length = swing.FindPropertyRelative("duration").floatValue;
            float impactStart = length * swing.FindPropertyRelative("impactStart").floatValue;
            float impactEnd = length * swing.FindPropertyRelative("impactEnd").floatValue;
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>("Assets/_Game/Animations/PirateSwordsman/Attack.anim");

            Assert.That(length, Is.EqualTo(0.56f).Within(0.001f));
            Assert.That(clip.length, Is.EqualTo(length).Within(0.001f));
            var bindings = AnimationUtility.GetObjectReferenceCurveBindings(clip);
            Assert.That(bindings, Has.Length.EqualTo(1));
            var frames = AnimationUtility.GetObjectReferenceCurve(clip, bindings[0]);
            Assert.That(frames, Has.Length.EqualTo(6));
            Assert.That(impactStart, Is.EqualTo(0.16f).Within(0.001f));
            Assert.That(impactEnd, Is.EqualTo(0.36f).Within(0.001f));
            Assert.That(frames[2].time, Is.EqualTo(impactStart).Within(0.001f));
            Assert.That(frames[3].time, Is.GreaterThan(impactStart).And.LessThan(impactEnd));
            Assert.That(frames[4].time, Is.EqualTo(impactEnd).Within(0.001f));
            Assert.That(config.FindProperty("recovery").floatValue, Is.EqualTo(0.56f));
            Assert.That(config.FindProperty("interruptedRecovery").floatValue, Is.EqualTo(0.32f));
            Assert.That(config.FindProperty("lateWindupBrace").floatValue, Is.EqualTo(0.08f));
        }
    }
}
