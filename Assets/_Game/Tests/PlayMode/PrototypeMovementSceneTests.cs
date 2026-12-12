using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Game.Tests.PlayMode
{
    public class PrototypeMovementSceneTests
    {
        private const string ScenePath = "Assets/_Game/Scenes/PrototypeMovement.unity";

        [UnityTest]
        public IEnumerator PrototypeLoadsWithAnActiveOrthographicMainCamera()
        {
            Assert.That(SceneUtility.GetBuildIndexByScenePath(ScenePath), Is.EqualTo(1),
                "Enable PrototypeMovement immediately after the main menu in the build.");

            var load = SceneManager.LoadSceneAsync(ScenePath, LoadSceneMode.Single);
            Assert.That(load, Is.Not.Null);
            yield return load;

            var scene = SceneManager.GetActiveScene();
            Assert.That(scene.isLoaded, Is.True);
            Assert.That(scene.path, Is.EqualTo(ScenePath));

            var camera = Camera.main;
            Assert.That(camera, Is.Not.Null, "PrototypeMovement must provide a MainCamera.");
            Assert.That(camera.gameObject.scene, Is.EqualTo(scene));
            Assert.That(camera.isActiveAndEnabled, Is.True);
            Assert.That(camera.orthographic, Is.True);
        }
    }
}
