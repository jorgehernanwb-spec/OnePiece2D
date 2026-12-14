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
                Assert.That(renderer.bounds.min.y, Is.LessThanOrEqualTo(world.yMin));
                Assert.That(renderer.bounds.max.y, Is.GreaterThanOrEqualTo(world.yMax));
                Assert.That(scenery.GetComponentsInChildren<Collider2D>(true), Is.Empty);
                Assert.That(roots.Count(root => root.GetComponent<Camera>() != null), Is.EqualTo(1));
                Assert.That(roots.Count(root => root.GetComponent<PrototypeRunHud>() != null), Is.EqualTo(1));
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        [TestCase(StartDeck, 8, 0, 0)]
        [TestCase(ForwardDeck, 6, 0, 2)]
        [TestCase(CargoDeck, 4, 2, 2)]
        [TestCase(AftDeck, 8, 3, 3)]
        public void RequiredEncounterContainsEveryPirateAndUsesDistinctIds(string path, int swords, int brawlers, int gunners)
        {
            var scene = EditorSceneManager.OpenPreviewScene(path);
            try
            {
                var roots = scene.GetRootGameObjects();
                var pirates = roots.Select(root => root.GetComponent<EncounterPirate>())
                    .Where(pirate => pirate != null).ToArray();
                var exit = roots.Select(root => root.GetComponent<DeckExit>()).Single(item => item != null);
                var data = new SerializedObject(exit.GetComponent<DeckEnemyObjective>());
                var members = data.FindProperty("members");
                var stages = data.FindProperty("stageSizes");
                int first = stages.GetArrayElementAtIndex(0).intValue;
                Assert.That(pirates.OfType<PirateSwordsman>().Count(), Is.EqualTo(swords));
                Assert.That(pirates.OfType<PirateBrawler>().Count(), Is.EqualTo(brawlers));
                Assert.That(pirates.OfType<PirateGunner>().Count(), Is.EqualTo(gunners));
                Assert.That(pirates.Select(pirate => pirate.ProgressId), Is.Unique);
                Assert.That(pirates.All(pirate => !string.IsNullOrWhiteSpace(pirate.ProgressId)), Is.True);
                Assert.That(Enumerable.Range(0, members.arraySize)
                    .Select(index => members.GetArrayElementAtIndex(index).objectReferenceValue), Is.EquivalentTo(pirates));
                Assert.That(Enumerable.Range(0, stages.arraySize)
                    .Sum(index => stages.GetArrayElementAtIndex(index).intValue), Is.EqualTo(pirates.Length));
                Assert.That(first, Is.EqualTo(path == AftDeck ? 6 : 8));
                Assert.That(stages.arraySize, Is.EqualTo(path == AftDeck ? 2 : 1));
                if (path == AftDeck)
                {
                    Assert.That(stages.GetArrayElementAtIndex(1).intValue, Is.EqualTo(8));
                    var opening = Enumerable.Range(0, first)
                        .Select(index => members.GetArrayElementAtIndex(index).objectReferenceValue).ToArray();
                    Assert.That(opening.OfType<PirateSwordsman>().Count(), Is.EqualTo(2));
                    Assert.That(opening.OfType<PirateBrawler>().Count(), Is.EqualTo(2));
                    Assert.That(opening.OfType<PirateGunner>().Count(), Is.EqualTo(2));
                }
                Assert.That(pirates.Count(pirate => pirate.gameObject.activeSelf), Is.EqualTo(first));

                var player = roots.Select(root => root.GetComponent<PrototypeRun>()).Single(item => item != null);
                bool reverse = path == ForwardDeck || path == CargoDeck;
                Assert.That(System.Math.Sign(exit.transform.position.x - player.transform.position.x), Is.EqualTo(reverse ? -1 : 1));
                var geometry = roots.Single(root => root.name == "Geometría transitable");
                var floor = geometry.GetComponentInChildren<BoxCollider2D>();
                var limits = player.GetComponent<PrototypeMovementBounds>().GetHorizontalLimits();
                Assert.That(floor.bounds.min.x, Is.LessThan(limits.x));
                Assert.That(floor.bounds.max.x, Is.GreaterThan(limits.y));
                Assert.That(geometry.GetComponentsInChildren<PolygonCollider2D>().Length, Is.EqualTo(path == ForwardDeck ? 0 : 1));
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
                Assert.That(data.FindProperty("waveId").stringValue, Is.EqualTo("prototype.initial.interior"));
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
                Assert.That(objective.FindProperty("members").GetArrayElementAtIndex(6).objectReferenceValue, Is.TypeOf<PirateGunner>());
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
                Assert.That(objective.FindProperty("members").GetArrayElementAtIndex(6).objectReferenceValue, Is.TypeOf<PirateGunner>());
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
                Assert.That(objective.FindProperty("members").GetArrayElementAtIndex(4).objectReferenceValue, Is.TypeOf<PirateGunner>());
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
                var boss = roots.Single(root => root.GetComponent<AlvidaBoss>() != null);
                var player = roots.Single(root => root.GetComponent<PrototypeRun>() != null);
                var floor = roots.Single(root => root.name == "Main deck").GetComponent<BoxCollider2D>();
                var limits = player.GetComponent<PrototypeMovementBounds>().GetHorizontalLimits();
                Assert.That(player.transform.position.x, Is.LessThan(0f));
                Assert.That(boss.transform.position.x, Is.GreaterThan(0f));
                Assert.That(boss.transform.position.x - player.transform.position.x, Is.GreaterThan(12f));
                Assert.That(floor.bounds.min.x, Is.LessThan(limits.x));
                Assert.That(floor.bounds.max.x, Is.GreaterThan(limits.y));
                Assert.That(roots.Any(root => root.name == "Far deck"), Is.False);
                Assert.That(roots.Count(root => root.GetComponent<FollowCamera2D>() != null), Is.EqualTo(1));
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(arena);
            }
        }
    }
}
