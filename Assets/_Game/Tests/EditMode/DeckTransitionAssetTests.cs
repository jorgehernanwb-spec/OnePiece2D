using System.Linq;
using Game.Cameras;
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
        private const string CargoDeck = "Assets/_Game/Scenes/PrototypeCargoDeck.unity";

        private const string AftDeck = "Assets/_Game/Scenes/PrototypeAftDeck.unity";

        private const string Arena = "Assets/_Game/Scenes/AlvidaArena.unity";

        [TestCase(StartDeck)]
        [TestCase(ForwardDeck)]
        [TestCase(CargoDeck)]
        [TestCase(AftDeck)]
        public void NavalSceneryCoversTheCameraWithoutAddingPhysics(string path)
        {
            var scene = EditorSceneManager.OpenPreviewScene(path);
            try
            {
                var roots = scene.GetRootGameObjects();
                var camera = roots.Select(root => root.GetComponent<FollowCamera2D>())
                    .Single(component => component != null);
                var world = new SerializedObject(camera).FindProperty("worldBounds").rectValue;
                var scenery = roots.Single(root => root.name.StartsWith("Naval scenery - ", System.StringComparison.Ordinal));
                var renderer = scenery.GetComponent<SpriteRenderer>();

                Assert.That(renderer, Is.Not.Null);
                Assert.That(renderer.enabled, Is.True);
                Assert.That(renderer.sprite, Is.Not.Null);
                Assert.That(renderer.sprite.texture.filterMode, Is.EqualTo(FilterMode.Point));
                Assert.That(renderer.sortingOrder, Is.LessThan(0));
                Assert.That(renderer.bounds.min.x, Is.LessThan(world.xMin));
                Assert.That(renderer.bounds.max.x, Is.GreaterThan(world.xMax));
                Assert.That(renderer.bounds.min.y, Is.EqualTo(world.yMin).Within(0.01f));
                Assert.That(renderer.bounds.max.y, Is.EqualTo(world.yMax).Within(0.01f));
                Assert.That(scenery.GetComponentsInChildren<Collider2D>(true), Is.Empty);
                Assert.That(roots.Count(root => root.GetComponent<Camera>() != null), Is.EqualTo(1));
                Assert.That(roots.Count(root => root.GetComponent<PrototypeRunHud>() != null), Is.EqualTo(1));
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        [Test]
        public void BuildStartsWithMainMenuThenPlayableDecksInForwardOrder()
        {
            Assert.That(EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path),
                Is.EqualTo(new[] { "Assets/_Game/Scenes/ShipMainMenu.unity", StartDeck, ForwardDeck, CargoDeck, AftDeck, Arena }));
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
                var exit = roots.Select(root => root.GetComponent<DeckExit>()).Single(value => value != null);
                var gate = new SerializedObject(exit);
                var objective = new SerializedObject(exit.GetComponent<DeckEnemyObjective>());
                Assert.That(gate.FindProperty("destination").stringValue, Is.EqualTo(CargoDeck));
                Assert.That(objective.FindProperty("enemy").objectReferenceValue, Is.TypeOf<PirateGunner>());
                Assert.That(objective.FindProperty("waveId").stringValue, Is.EqualTo(gate.FindProperty("waveId").stringValue));
                Assert.That(roots.Any(root => root.GetComponent<AlvidaBoss>() != null), Is.False);
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(destination);
            }

            var cargo = EditorSceneManager.OpenPreviewScene(CargoDeck);
            try
            {
                var exit = cargo.GetRootGameObjects().Select(root => root.GetComponent<DeckExit>())
                    .Single(value => value != null);
                var gate = new SerializedObject(exit);
                var objective = new SerializedObject(exit.GetComponent<DeckEnemyObjective>());
                Assert.That(gate.FindProperty("destination").stringValue, Is.EqualTo(AftDeck));
                Assert.That(objective.FindProperty("enemy").objectReferenceValue, Is.TypeOf<PirateGunner>());
                Assert.That(objective.FindProperty("waveId").stringValue, Is.EqualTo(gate.FindProperty("waveId").stringValue));
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(cargo);
            }

            var aft = EditorSceneManager.OpenPreviewScene(AftDeck);
            try
            {
                var roots = aft.GetRootGameObjects();
                Assert.That(roots.Count(root => root.GetComponent<PrototypeRun>() != null), Is.EqualTo(1));
                var exit = roots.Select(root => root.GetComponent<DeckExit>()).Single(value => value != null);
                Assert.That(new SerializedObject(exit).FindProperty("destination").stringValue, Is.EqualTo(Arena));
                var objective = new SerializedObject(exit.GetComponent<DeckEnemyObjective>());
                Assert.That(objective.FindProperty("enemy").objectReferenceValue, Is.TypeOf<PirateGunner>());
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(aft);
            }

            var arena = EditorSceneManager.OpenPreviewScene(Arena);
            try
            {
                var roots = arena.GetRootGameObjects();
                Assert.That(roots.Count(root => root.GetComponent<AlvidaBoss>() != null), Is.EqualTo(1));
                Assert.That(roots.Count(root => root.GetComponent<Camera>() != null), Is.EqualTo(1));
                Assert.That(roots.Count(root => root.GetComponent<PrototypeRunHud>() != null), Is.EqualTo(1));
                Assert.That(roots.Any(root => root.GetComponent<DeckExit>() != null), Is.False);
                Assert.That(roots.Any(root => root.GetComponent<AlvidaCombatPreview>() != null), Is.False);
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(arena);
            }
        }
    }
}
