using System.Linq;
using Game.Enemies;
using Game.Player;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class DeckTransitionAssetTests
    {
        private const string StartDeck = "Assets/_Game/Scenes/PrototypeMovement.unity";
        private const string ForwardDeck = "Assets/_Game/Scenes/PrototypeForwardDeck.unity";

        [Test]
        public void BuildContainsOnlyThePlayableDecksInForwardOrder()
        {
            Assert.That(EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path),
                Is.EqualTo(new[] { StartDeck, ForwardDeck }));
            var initial = EditorSceneManager.OpenPreviewScene(StartDeck);
            try
            {
                var roots = initial.GetRootGameObjects();
                var exit = roots.Select(root => root.GetComponent<DeckExit>()).Single(value => value != null);
                var data = new SerializedObject(exit);
                Assert.That(data.FindProperty("destination").stringValue, Is.EqualTo(ForwardDeck));
                Assert.That(data.FindProperty("waveId").stringValue, Is.EqualTo(PrototypeEncounterProgress.DeckWave));
                Assert.That(data.FindProperty("run").objectReferenceValue, Is.Not.Null);
                Assert.That(exit.GetComponent<BoxCollider2D>().isTrigger, Is.True);
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(initial);
            }

            var destination = EditorSceneManager.OpenPreviewScene(ForwardDeck);
            try
            {
                var roots = destination.GetRootGameObjects();
                Assert.That(roots.Count(root => root.GetComponent<PrototypeRun>() != null), Is.EqualTo(1));
                Assert.That(roots.Count(root => root.GetComponent<PrototypeRunHud>() != null), Is.EqualTo(1));
                Assert.That(roots.Any(root => root.GetComponent<DeckExit>() != null), Is.False);
                Assert.That(roots.Any(root => root.GetComponent<AlvidaBoss>() != null), Is.False);
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(destination);
            }
        }
    }
}
