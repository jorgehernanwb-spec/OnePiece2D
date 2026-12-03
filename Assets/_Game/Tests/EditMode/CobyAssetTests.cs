using Game.Combat;
using Game.Npc;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class CobyAssetTests
    {
        [Test]
        public void PrefabKeepsTerrainQueriesAndHasNoCombatOrContactComponents()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Game/Prefabs/CobyObserver.prefab");
            Assert.That(prefab, Is.Not.Null);
            Assert.That(prefab.GetComponent<CobyObserver>(), Is.Not.Null);
            Assert.That(prefab.GetComponent<NearbyCombat>(), Is.Not.Null);
            Assert.That(prefab.GetComponent<Rigidbody2D>().bodyType, Is.EqualTo(RigidbodyType2D.Kinematic));
            Assert.That(prefab.GetComponentsInChildren<Collider2D>(true), Is.Empty);
            foreach (var child in prefab.GetComponentsInChildren<Transform>(true))
                Assert.That(child.gameObject.layer, Is.EqualTo(LayerMask.NameToLayer("Ignore Raycast")));
            Assert.That(prefab.GetComponentsInChildren<DamageReceiver>(), Is.Empty);
            Assert.That(prefab.GetComponentsInChildren<AttackHitbox>(), Is.Empty);
            var renderer = prefab.GetComponentInChildren<SpriteRenderer>();
            Assert.That(renderer.color, Is.EqualTo(Color.white));
            Assert.That(renderer.sharedMaterial.shader.name, Is.EqualTo("Universal Render Pipeline/2D/Sprite-Lit-Default"));

            var follow = new SerializedObject(prefab.GetComponent<CobyObserver>());
            Assert.That(follow.FindProperty("idealDistance").floatValue, Is.EqualTo(2.5f));
            Assert.That(follow.FindProperty("minimumDistance").floatValue, Is.EqualTo(2f));
            Assert.That(follow.FindProperty("followThreshold").floatValue, Is.EqualTo(3f));
            var movement = new SerializedObject(prefab.GetComponent<ObserverMotor>());
            Assert.That(movement.FindProperty("terrain").intValue, Is.EqualTo(1));
            Assert.That(movement.FindProperty("speed").floatValue, Is.EqualTo(3.4f));
        }

        [TestCase("idle", "Idle", 6)]
        [TestCase("walk", "Walk", 8)]
        [TestCase("look", "Look", 4)]
        [TestCase("scaredCover", "ScaredCover", 6)]
        [TestCase("jump", "Jump", 4)]
        [TestCase("fall", "Fall", 4)]
        [TestCase("land", "Land", 4)]
        public void SequencesUseOrderedSpritesAtTheSharedShoeLine(string field, string prefix, int count)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Game/Prefabs/CobyObserver.prefab");
            var visual = prefab.GetComponentInChildren<ObserverPresentation>();
            Assert.That(visual.transform.localPosition, Is.EqualTo(Vector3.zero));
            Assert.That(visual.transform.localScale, Is.EqualTo(Vector3.one));
            var list = new SerializedObject(visual).FindProperty(field);
            Assert.That(list.arraySize, Is.EqualTo(count));

            var pixels = new Texture2D(2, 2);
            try
            {
                for (int i = 0; i < count; i++)
                {
                    var frame = list.GetArrayElementAtIndex(i).objectReferenceValue as Sprite;
                    Assert.That(frame, Is.Not.Null);
                    Assert.That(frame.name, Is.EqualTo($"{prefix}_{i + 1:00}"));
                    Assert.That(frame.rect.size, Is.EqualTo(new Vector2(512f, 384f)));
                    Assert.That(frame.pixelsPerUnit, Is.EqualTo(160f));
                    Assert.That(frame.pivot.x, Is.EqualTo(256f).Within(0.01f));
                    string path = AssetDatabase.GetAssetPath(frame);
                    var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                    Assert.That(importer.filterMode, Is.EqualTo(FilterMode.Point));
                    Assert.That(importer.textureCompression, Is.EqualTo(TextureImporterCompression.Uncompressed));
                    Assert.That(importer.alphaIsTransparency, Is.True);
                    Assert.That(pixels.LoadImage(System.IO.File.ReadAllBytes(path)), Is.True);
                    var colors = pixels.GetPixels32();
                    int bottom = System.Array.FindIndex(colors, color => color.a >= 224) / pixels.width;
                    int top = System.Array.FindLastIndex(colors, color => color.a >= 224) / pixels.width;
                    Assert.That(frame.pivot.y, Is.EqualTo(bottom).Within(0.01f));
                    Assert.That(top - bottom + 1, prefix is "Idle" or "Walk" or "Look"
                        ? Is.InRange(200, 215) : Is.InRange(140, 215));
                }
            }
            finally
            {
                Object.DestroyImmediate(pixels);
            }
        }
    }
}
