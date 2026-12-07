#if UNITY_EDITOR
using System.Collections;
using Game.Enemies;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Game.Tests.PlayMode
{
    public sealed class AlvidaMovementTests
    {
        private AlvidaMotor alvida;
        private Rigidbody2D body;
        private BoxCollider2D hull;
        private SpriteRenderer sprite;
        private Animator animator;

        [UnitySetUp]
        public IEnumerator LoadPreview()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(
                "Assets/_Game/Scenes/AlvidaMovementPreview.unity", new LoadSceneParameters(LoadSceneMode.Single));
            alvida = Object.FindAnyObjectByType<AlvidaMotor>();
            Assert.That(alvida, Is.Not.Null);
            Assert.That(alvida.Target, Is.Not.Null);
            body = alvida.GetComponent<Rigidbody2D>();
            hull = alvida.GetComponent<BoxCollider2D>();
            sprite = alvida.GetComponent<SpriteRenderer>();
            animator = alvida.GetComponent<Animator>();
        }

        [UnityTest]
        public IEnumerator ApproachesAtWalkingSpeedAndHoldsMaceDistanceWithoutChatter()
        {
            float start = body.position.x;
            yield return Steps(30);
            Assert.That(body.position.x, Is.GreaterThan(start + 0.4f));
            Assert.That(body.linearVelocityX, Is.EqualTo(1.55f).Within(0.02f));
            Assert.That(sprite.flipX, Is.False);
            Assert.That(animator.GetBool("Walking"), Is.True);
            Assert.That(animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"), Is.True);
            Assert.That(sprite.sprite.name, Does.StartWith("Idle_"));

            yield return Steps(110);
            Assert.That(alvida.Target.position.x - body.position.x, Is.EqualTo(1.8f).Within(0.035f));
            Assert.That(animator.GetBool("Walking"), Is.False);
            Assert.That(animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"), Is.True);
            Assert.That(sprite.sprite.name, Does.StartWith("Idle_"));
            float stopped = body.position.x;
            alvida.Target.position += Vector3.right * 0.1f;
            yield return Steps(20);
            Assert.That(body.position.x, Is.EqualTo(stopped).Within(0.005f));
            Assert.That(alvida.Supported, Is.True);
            Assert.That(hull.bounds.min.y, Is.EqualTo(0f).Within(0.025f));
        }

        [UnityTest]
        public IEnumerator StopsAtUnsupportedDeckEdgeWithoutDrifting()
        {
            alvida.Target.position = new Vector3(7f, 0f, 0f);
            yield return Steps(200);
            Assert.That(hull.bounds.max.x, Is.InRange(2.9f, 3f));
            float edge = body.position.x;
            yield return Steps(35);
            Assert.That(body.position.x, Is.EqualTo(edge).Within(0.005f));
            Assert.That(alvida.Supported, Is.True);
            Assert.That(hull.bounds.min.y, Is.EqualTo(0f).Within(0.025f));
        }

        [UnityTest]
        public IEnumerator TurnsLeftAndKeepsTheFullHullInsideArena()
        {
            alvida.Target.position = new Vector3(-8f, 0f, 0f);
            yield return Steps(120);
            Assert.That(sprite.flipX, Is.True);
            Assert.That(hull.bounds.min.x, Is.EqualTo(-4f).Within(0.015f));
            Assert.That(alvida.Supported, Is.True);
            Assert.That(body.linearVelocityX, Is.EqualTo(0f).Within(0.005f));
        }

        [UnityTest]
        public IEnumerator StopsBeforeAWallWithoutClimbingOrPushingIt()
        {
            var wall = new GameObject("Solid test wall");
            wall.transform.position = new Vector3(0f, 0.9f, 0f);
            var wallCollider = wall.AddComponent<BoxCollider2D>();
            wallCollider.size = new Vector2(0.2f, 1.8f);
            alvida.Target.position = new Vector3(5f, 0f, 0f);
            try
            {
                yield return Steps(140);
                Assert.That(hull.bounds.max.x, Is.InRange(-0.19f, -0.1f));
                Assert.That(body.linearVelocityX, Is.EqualTo(0f).Within(0.005f));
                Assert.That(hull.bounds.min.y, Is.EqualTo(0f).Within(0.025f));
            }
            finally
            {
                Object.Destroy(wall);
            }
        }

        private static IEnumerator Steps(int count)
        {
            for (int index = 0; index < count; index++)
                yield return new WaitForFixedUpdate();
        }
    }
}
#endif
