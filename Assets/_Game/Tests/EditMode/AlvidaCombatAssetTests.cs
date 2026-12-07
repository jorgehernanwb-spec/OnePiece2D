using System.Linq;
using Game.Combat;
using Game.Enemies;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Tests.EditMode
{
    public sealed class AlvidaCombatAssetTests
    {
        private const string ScenePath = "Assets/_Game/Scenes/AlvidaCombatPreview.unity";

        [Test]
        public void PreviewIsIndependentAndUsesTheMovementPrefabAndRealDefense()
        {
            Assert.That(EditorBuildSettings.scenes.Any(scene => scene.path == ScenePath), Is.False);
            Scene preview = EditorSceneManager.OpenPreviewScene(ScenePath);
            try
            {
                var roots = preview.GetRootGameObjects();
                var combat = roots.Select(root => root.GetComponent<AlvidaCombat>()).Single(item => item != null);
                var motor = combat.GetComponent<AlvidaMotor>();
                Assert.That(PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(motor.gameObject),
                    Is.EqualTo("Assets/_Game/Prefabs/AlvidaMovementPreview.prefab"));
                Assert.That(combat.Target, Is.Not.Null);
                Assert.That(motor.Target, Is.SameAs(combat.Target.transform));
                Assert.That(combat.GetComponent<AlvidaCombatPreview>(), Is.Not.Null);
                Assert.That(combat.Automatic, Is.True);
                Assert.That(roots.SelectMany(root => root.GetComponentsInChildren<DamageReceiver>()),
                    Is.EquivalentTo(new DamageReceiver[] { combat.Target, combat.GetComponent<AlvidaBoss>() }));
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(preview);
            }
        }

        [Test]
        public void AttackProfilesHaveDistinctShapesAndBalance()
        {
            var actor = new GameObject("Alvida profiles");
            actor.SetActive(false);
            try
            {
                var combat = actor.AddComponent<AlvidaCombat>();
                var sweep = combat.Profile(AlvidaAttack.Sweep);
                var smash = combat.Profile(AlvidaAttack.Smash);
                var impact = combat.Profile(AlvidaAttack.Impact);
                Assert.That(sweep.IsValid && smash.IsValid && impact.IsValid, Is.True);
                Assert.That(combat.Profile((AlvidaAttack)99).IsValid, Is.False);
                Assert.That(sweep.size.x, Is.GreaterThan(sweep.size.y));
                Assert.That(smash.size.y, Is.GreaterThan(smash.size.x));
                Assert.That(impact.Area(Vector2.zero, 1).yMax, Is.LessThan(sweep.Area(Vector2.zero, 1).yMin));
                Assert.That(smash.anticipation, Is.GreaterThan(impact.anticipation));
                Assert.That(impact.anticipation, Is.GreaterThan(sweep.anticipation));
                Assert.That(sweep.recovery, Is.LessThan(smash.recovery));
                Assert.That(sweep.recovery, Is.LessThan(impact.recovery));
                Assert.That(smash.damage, Is.GreaterThan(impact.damage));
                Assert.That(impact.damage, Is.GreaterThan(sweep.damage));
            }
            finally
            {
                Object.DestroyImmediate(actor);
            }
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void ConfiguredZoneMirrorsAroundTheMaceOrigin(int facing)
        {
            var profile = new AlvidaAttackProfile(0.2f, 0.1f, 0.3f, new Vector2(1.5f, 0.4f),
                new Vector2(2f, 0.8f), 12f, MeleeKind.Sword);
            Rect area = profile.Area(new Vector2(2f, 3f), facing);
            Assert.That(area.center.x, Is.EqualTo(2f + 1.5f * facing).Within(0.001f));
            Assert.That(area.yMin, Is.EqualTo(3f).Within(0.001f));
            Assert.That(area.size, Is.EqualTo(profile.size));
        }
    }
}
