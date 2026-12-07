using Game.Enemies;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class AlvidaMovementAssetTests
    {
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
            Assert.That(controller.parameters, Has.Length.EqualTo(1));
            Assert.That(controller.parameters[0].name, Is.EqualTo("Walking"));
            Assert.That(controller.parameters[0].type, Is.EqualTo(AnimatorControllerParameterType.Bool));
            Assert.That(controller.layers[0].stateMachine.defaultState.motion, Is.SameAs(
                AssetDatabase.LoadAssetAtPath<AnimationClip>(
                    "Assets/_Game/Art/Characters/Alvida/ALVIDA-002/Alvida_Idle.anim")));
        }

        [Test]
        public void WalkTransitionsAreConfiguredButEntryWaitsForTheRealClip()
        {
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(
                "Assets/_Game/Art/Characters/Alvida/AlvidaMovementPreview.controller");
            var machine = controller.layers[0].stateMachine;
            Assert.That(machine.states, Has.Length.EqualTo(2));
            var idle = machine.defaultState;
            Assert.That(idle.name, Is.EqualTo("Idle"));
            Assert.That(idle.motion, Is.Not.Null);
            Assert.That(idle.transitions, Has.Length.EqualTo(1));
            var enter = idle.transitions[0];
            var walk = enter.destinationState;
            Assert.That(walk, Is.Not.Null);
            Assert.That(walk.name, Is.EqualTo("Walk"));
            Assert.That(walk.motion, Is.Null);
            Assert.That(enter.mute, Is.True);
            AssertTransition(enter, AnimatorConditionMode.If);

            Assert.That(walk.transitions, Has.Length.EqualTo(1));
            var exit = walk.transitions[0];
            Assert.That(exit.destinationState, Is.SameAs(idle));
            Assert.That(exit.mute, Is.False);
            AssertTransition(exit, AnimatorConditionMode.IfNot);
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
