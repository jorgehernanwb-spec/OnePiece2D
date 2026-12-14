using System.Linq;
using Game.Combat;
using Game.Enemies;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Tests.EditMode
{
    public sealed class AlvidaCombatAssetTests
    {
        private const string ScenePath = "Assets/_Game/Scenes/AlvidaCombatPreview.unity";

        [TestCase("Sweep", 0.84f, new[] { 0f, 0.12f, 0.24f, 0.36f, 0.44f, 0.52f, 0.64f, 0.74f })]
        [TestCase("Smash", 1.40f, new[] { 0f, 0.20f, 0.44f, 0.70f, 0.75f, 0.82f, 1.01f, 1.20f })]
        [TestCase("Impact", 1.43f, new[] { 0f, 0.22f, 0.44f, 0.55f, 0.73f, 1.08f })]
        [TestCase("Hit", 0.60f, new[] { 0f, 0.15f, 0.30f, 0.45f })]
        public void CombatClipUsesItsSpritesAtTheExpectedTimes(string stateName, float duration, float[] times)
        {
            var clip = CheckSpriteClip(stateName, duration, times);

            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Game/Prefabs/AlvidaMovementPreview.prefab");
            Assert.That(prefab.GetComponent<AlvidaAttackPresentation>(), Is.Not.Null);
            var controller = (AnimatorController)prefab.GetComponent<Animator>().runtimeAnimatorController;
            var state = controller.layers[0].stateMachine.states.Single(item => item.state.name == stateName).state;
            Assert.That(state.motion, Is.SameAs(clip));
            Assert.That(state.timeParameterActive, Is.True);
            Assert.That(state.timeParameter, Is.EqualTo($"{stateName}Time"));
        }

        [Test]
        public void DefeatClipHasHighestPriorityAndCanOnlyExitWhenDefeatIsCleared()
        {
            var clip = CheckSpriteClip("Defeat", 1.68f, new[] { 0f, 0.18f, 0.36f, 0.60f, 0.84f, 1.08f, 1.32f, 1.50f });
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Game/Prefabs/AlvidaMovementPreview.prefab");
            var controller = (AnimatorController)prefab.GetComponent<Animator>().runtimeAnimatorController;
            var machine = controller.layers[0].stateMachine;
            var state = machine.states.Single(item => item.state.name == "Defeat").state;
            Assert.That(state.motion, Is.SameAs(clip));
            var enter = machine.anyStateTransitions[0];
            Assert.That(enter.destinationState, Is.SameAs(state));
            Assert.That(enter.canTransitionToSelf, Is.False);
            Assert.That(enter.hasExitTime, Is.False);
            Assert.That(enter.conditions.Single().parameter, Is.EqualTo("Defeated"));
            Assert.That(enter.conditions.Single().mode, Is.EqualTo(AnimatorConditionMode.If));
            var reset = state.transitions.Single();
            Assert.That(reset.destinationState, Is.SameAs(machine.defaultState));
            Assert.That(reset.hasExitTime, Is.False);
            Assert.That(reset.conditions.Single().parameter, Is.EqualTo("Defeated"));
            Assert.That(reset.conditions.Single().mode, Is.EqualTo(AnimatorConditionMode.IfNot));
        }

        [Test]
        public void StaggerCanBeSampledWithEitherFacingAndStaysOutsideTheCombatController()
        {
            var clip = CheckSpriteClip("Stagger", 0.90f, new[] { 0f, 0.17f, 0.36f, 0.57f, 0.74f });
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Game/Prefabs/AlvidaMovementPreview.prefab");
            var controller = (AnimatorController)prefab.GetComponent<Animator>().runtimeAnimatorController;
            Assert.That(controller.animationClips.Contains(clip), Is.False);
            var idle = (AnimationClip)controller.layers[0].stateMachine.defaultState.motion;
            var preview = Object.Instantiate(prefab);
            try
            {
                var renderer = preview.GetComponent<SpriteRenderer>();
                preview.GetComponent<Animator>().fireEvents = false;
                clip.SampleAnimation(preview, 0.08f);
                Assert.That(renderer.sprite, Is.Not.Null);
                Assert.That(renderer.sprite.name, Is.EqualTo("Stagger_01"));
                Assert.That(renderer.flipX, Is.False);

                renderer.flipX = true;
                clip.SampleAnimation(preview, 0.89f);
                Assert.That(renderer.sprite.name, Is.EqualTo("Stagger_05"));
                Assert.That(renderer.flipX, Is.True);
                idle.SampleAnimation(preview, 0f);
                Assert.That(renderer.sprite.name, Is.EqualTo("Idle_01"));
                Assert.That(renderer.flipX, Is.True);
            }
            finally
            {
                Object.DestroyImmediate(preview);
            }
        }

        private static AnimationClip CheckSpriteClip(string stateName, float duration, float[] times)
        {
            const string path = "Assets/_Game/Art/Characters/Alvida/ALVIDA-011";
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>($"{path}/Alvida_{stateName}.anim");
            Assert.That(clip, Is.Not.Null);
            Assert.That(clip.isLooping, Is.False);
            Assert.That(clip.length, Is.EqualTo(duration).Within(0.001f));
            Assert.That(clip.events, Is.Empty);
            var binding = AnimationUtility.GetObjectReferenceCurveBindings(clip).Single();
            Assert.That(binding.type, Is.EqualTo(typeof(SpriteRenderer)));
            Assert.That(binding.path, Is.Empty);
            Assert.That(binding.propertyName, Is.EqualTo("m_Sprite"));
            var keys = AnimationUtility.GetObjectReferenceCurve(clip, binding);
            Assert.That(keys, Has.Length.EqualTo(times.Length));
            for (int i = 0; i < times.Length; i++)
            {
                string assetPath = $"{path}/{stateName}/{stateName}_{i + 1:00}.png";
                var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
                Assert.That(sprite, Is.Not.Null, assetPath);
                Assert.That(keys[i].value, Is.SameAs(sprite));
                Assert.That(keys[i].time, Is.EqualTo(times[i]).Within(0.001f));
                Assert.That(sprite.rect.size, Is.EqualTo(new Vector2(768f, 512f)), assetPath);
                Assert.That(sprite.pivot, Is.EqualTo(new Vector2(384f, 37f)), assetPath);
                Assert.That(sprite.pixelsPerUnit, Is.EqualTo(206f), assetPath);
                var importer = (TextureImporter)AssetImporter.GetAtPath(assetPath);
                Assert.That(importer.spriteImportMode, Is.EqualTo(SpriteImportMode.Single), assetPath);
                Assert.That(importer.filterMode, Is.EqualTo(FilterMode.Point), assetPath);
                Assert.That(importer.textureCompression, Is.EqualTo(TextureImporterCompression.Uncompressed), assetPath);
                Assert.That(importer.alphaIsTransparency, Is.True, assetPath);
            }

            return clip;
        }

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
