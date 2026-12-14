using System.Linq;
using Game.Enemies;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class AlvidaMovementAssetTests
    {
        private const string WalkArtPath = "Assets/_Game/Art/Characters/Alvida/ALVIDA-011";

        [Test]
        public void MovementPrefabKeepsTheIdleArtAndMovementSettings()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Game/Prefabs/AlvidaMovementPreview.prefab");
            Assert.That(prefab, Is.Not.Null);
            var motor = prefab.GetComponent<AlvidaMotor>();
            Assert.That(motor, Is.Not.Null);
            var settings = new SerializedObject(motor);
            Assert.That(settings.FindProperty("walkSpeed").floatValue, Is.EqualTo(1.55f));
            Assert.That(settings.FindProperty("stoppingDistance").floatValue, Is.EqualTo(1.8f));
            Assert.That(prefab.transform.localScale, Is.EqualTo(Vector3.one));
            var sprite = prefab.GetComponent<SpriteRenderer>().sprite;
            Assert.That(sprite.pixelsPerUnit, Is.EqualTo(206f));
            Assert.That(sprite.pivot, Is.EqualTo(new Vector2(256f, 37f)));

            var body = prefab.GetComponent<Rigidbody2D>();
            Assert.That(body.bodyType, Is.EqualTo(RigidbodyType2D.Dynamic));
            Assert.That(body.constraints, Is.EqualTo(RigidbodyConstraints2D.FreezeRotation));
            Assert.That(prefab.GetComponent<BoxCollider2D>().isTrigger, Is.False);

            var controller = (AnimatorController)prefab.GetComponent<Animator>().runtimeAnimatorController;
            Assert.That(controller.parameters.Single(parameter => parameter.name == "Walking").type,
                Is.EqualTo(AnimatorControllerParameterType.Bool));
            Assert.That(controller.layers[0].stateMachine.defaultState.motion, Is.SameAs(
                AssetDatabase.LoadAssetAtPath<AnimationClip>(
                    "Assets/_Game/Art/Characters/Alvida/ALVIDA-002/Alvida_Idle.anim")));
        }

        [Test]
        public void WalkingParameterSwitchesBetweenTheIdleAndWalkClips()
        {
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(
                "Assets/_Game/Art/Characters/Alvida/AlvidaMovementPreview.controller");
            var machine = controller.layers[0].stateMachine;
            var idle = machine.defaultState;
            Assert.That(idle.name, Is.EqualTo("Idle"));
            Assert.That(idle.motion, Is.Not.Null);
            Assert.That(idle.transitions, Has.Length.EqualTo(1));
            var enter = idle.transitions[0];
            var walk = enter.destinationState;
            Assert.That(walk, Is.Not.Null);
            Assert.That(walk.name, Is.EqualTo("Walk"));
            Assert.That(walk.motion, Is.SameAs(
                AssetDatabase.LoadAssetAtPath<AnimationClip>($"{WalkArtPath}/Alvida_Walk.anim")));
            Assert.That(enter.mute, Is.False);
            AssertTransition(enter, AnimatorConditionMode.If);

            Assert.That(walk.transitions, Has.Length.EqualTo(1));
            var exit = walk.transitions[0];
            Assert.That(exit.destinationState, Is.SameAs(idle));
            Assert.That(exit.mute, Is.False);
            AssertTransition(exit, AnimatorConditionMode.IfNot);
        }

        [Test]
        public void WalkLoopsThroughEightImportedSpritesAtEightFramesPerSecond()
        {
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>($"{WalkArtPath}/Alvida_Walk.anim");
            Assert.That(clip, Is.Not.Null);
            Assert.That(clip.frameRate, Is.EqualTo(8f));
            Assert.That(clip.length, Is.EqualTo(1f).Within(0.001f));
            Assert.That(clip.isLooping, Is.True);
            Assert.That(clip.events, Is.Empty);

            var bindings = AnimationUtility.GetObjectReferenceCurveBindings(clip);
            Assert.That(bindings, Has.Length.EqualTo(1));
            Assert.That(bindings[0].type, Is.EqualTo(typeof(SpriteRenderer)));
            Assert.That(bindings[0].path, Is.Empty);
            Assert.That(bindings[0].propertyName, Is.EqualTo("m_Sprite"));
            var frames = AnimationUtility.GetObjectReferenceCurve(clip, bindings[0]);
            Assert.That(frames, Has.Length.EqualTo(8));
            for (int index = 0; index < frames.Length; index++)
            {
                var path = $"{WalkArtPath}/Walk/Walk_{index + 1:00}.png";
                var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                Assert.That(sprite, Is.Not.Null, path);
                Assert.That(frames[index].value, Is.SameAs(sprite));
                Assert.That(frames[index].time, Is.EqualTo(index / 8f));
                Assert.That(sprite.rect.size, Is.EqualTo(new Vector2(512f, 512f)), path);
                Assert.That(sprite.pixelsPerUnit, Is.EqualTo(206f), path);
                Assert.That(sprite.pivot, Is.EqualTo(new Vector2(256f, 37f)), path);
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                Assert.That(importer.spriteImportMode, Is.EqualTo(SpriteImportMode.Single), path);
                Assert.That(importer.filterMode, Is.EqualTo(FilterMode.Point), path);
                Assert.That(importer.textureCompression, Is.EqualTo(TextureImporterCompression.Uncompressed), path);
                Assert.That(importer.alphaIsTransparency, Is.True, path);
            }
        }

        private static void AssertTransition(AnimatorStateTransition transition, AnimatorConditionMode mode)
        {
            Assert.That(transition.hasExitTime, Is.False);
            Assert.That(transition.duration, Is.Zero);
            Assert.That(transition.conditions, Has.Length.EqualTo(1));
            Assert.That(transition.conditions[0].parameter, Is.EqualTo("Walking"));
            Assert.That(transition.conditions[0].mode, Is.EqualTo(mode));
        }
    }
}
