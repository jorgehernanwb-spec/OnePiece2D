using System.IO;
using System.Linq;
using Game.Enemies;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class GunnerAssetTests
    {
        private const string Root = "Assets/_Game";
        private static GameObject Prefab =>
            AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Prefabs/PirateGunner.prefab");

        [Test]
        public void PrefabUsesTheSharedMotorAndConfigurableStats()
        {
            var sword = AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Prefabs/PirateSwordsman.prefab");
            var gunner = Prefab.GetComponent<PirateGunner>();
            var settings = new SerializedObject(gunner);
            var motor = new SerializedObject(Prefab.GetComponent<SwordsmanMotor>());
            var swordMotor = new SerializedObject(sword.GetComponent<SwordsmanMotor>());
            Assert.That(gunner.MaximumHealth, Is.EqualTo(100f));
            Assert.That(settings.FindProperty("detectionRange").floatValue, Is.EqualTo(18f));
            Assert.That(settings.FindProperty("firingRange").floatValue, Is.EqualTo(17.5f));
            Assert.That(settings.FindProperty("gunBash.damage").floatValue, Is.EqualTo(7f));
            Assert.That(motor.FindProperty("walkSpeed").floatValue, Is.EqualTo(swordMotor.FindProperty("walkSpeed").floatValue));
            Assert.That(settings.FindProperty("shotDamage").floatValue, Is.EqualTo(12f));
            Assert.That(settings.FindProperty("aimDuration").floatValue, Is.EqualTo(0.45f));
            Assert.That(settings.FindProperty("reloadDuration").floatValue, Is.EqualTo(1.50f));
            Assert.That(settings.FindProperty("bulletSprite").objectReferenceValue, Is.Not.Null);
            Assert.That(Prefab.GetComponent<SwordsmanJumpPlanner>(), Is.Not.Null);
            Assert.That(Prefab.transform.localScale, Is.EqualTo(Vector3.one));
        }

        [Test]
        public void GunnerKeepsASolidDynamicHullForTerrainAndDamageQueries()
        {
            var hull = Prefab.GetComponent<BoxCollider2D>();
            var body = Prefab.GetComponent<Rigidbody2D>();
            Assert.That(hull, Is.Not.Null);
            Assert.That(hull.isTrigger, Is.False);
            Assert.That(Prefab.layer, Is.EqualTo(0));
            Assert.That(body.bodyType, Is.EqualTo(RigidbodyType2D.Dynamic));
            Assert.That(body.collisionDetectionMode, Is.EqualTo(CollisionDetectionMode2D.Continuous));
        }

        [Test]
        public void GunBashKeepsTheFrontalHitboxInSyncWithFrameFour()
        {
            var settings = new SerializedObject(Prefab.GetComponent<PirateGunner>());
            float duration = settings.FindProperty("gunBash.duration").floatValue;
            Assert.That(settings.FindProperty("gunBashRange").floatValue, Is.EqualTo(1.2f));
            Assert.That(settings.FindProperty("gunBashRecovery").floatValue, Is.EqualTo(0.65f));
            Assert.That(settings.FindProperty("gunBash.impactStart").floatValue * duration, Is.EqualTo(0.25f).Within(0.001f));
            Assert.That(settings.FindProperty("gunBash.impactEnd").floatValue * duration, Is.EqualTo(0.34f).Within(0.001f));
            var offset = settings.FindProperty("gunBash.offset").vector2Value;
            var size = settings.FindProperty("gunBash.size").vector2Value;
            Assert.That(offset.x - size.x / 2f, Is.Positive);
            Assert.That(offset.x + size.x / 2f, Is.EqualTo(1.2f).Within(0.001f));

            var clip = Prefab.GetComponent<Animator>().runtimeAnimatorController.animationClips.Single(c => c.name == "GunBash");
            var binding = AnimationUtility.GetObjectReferenceCurveBindings(clip).Single();
            var keys = AnimationUtility.GetObjectReferenceCurve(clip, binding);
            Assert.That(keys.Take(5).Select(key => key.value.name),
                Is.EqualTo(Enumerable.Range(1, 5).Select(frame => $"GunBash_{frame:00}")));
            Assert.That(keys[3].time, Is.EqualTo(0.25f).Within(0.001f));
            Assert.That(keys[4].time, Is.EqualTo(0.34f).Within(0.001f));
            Assert.That(clip.length - keys[4].time, Is.EqualTo(0.65f).Within(0.001f));
        }

        [Test]
        public void VisualReferencesShareMaterialAndUseCleanSourceTextures()
        {
            var sword = AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Prefabs/PirateSwordsman.prefab");
            foreach (var prefab in new[] { sword, Prefab })
            {
                var renderer = prefab.GetComponent<SpriteRenderer>();
                var importer = (TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(renderer.sprite));
                Assert.That(renderer.sharedMaterial, Is.EqualTo(sword.GetComponent<SpriteRenderer>().sharedMaterial));
                Assert.That(prefab.GetComponent<Animator>().applyRootMotion, Is.False);
                Assert.That(prefab.transform.localScale, Is.EqualTo(Vector3.one));
                Assert.That(importer.alphaIsTransparency, Is.True);
                Assert.That(importer.textureCompression, Is.EqualTo(TextureImporterCompression.Uncompressed));
                var settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                Assert.That(settings.spriteAlignment, Is.EqualTo((int)SpriteAlignment.Custom));
            }

            var image = new Texture2D(2, 2);
            try
            {
                Assert.That(image.LoadImage(File.ReadAllBytes(Root + "/Art/Characters/PirateGunner/Aim/Aim_06.png")), Is.True);
                var pixels = image.GetPixels32();
                int paleRim = 0;
                int enclosedWhite = 0;
                int row = image.width;
                int[] neighbors = { -row - 1, -row, -row + 1, -1, 1, row - 1, row, row + 1 };
                for (int y = 1; y < image.height - 1; y++)
                for (int x = 1; x < row - 1; x++)
                {
                    int index = y * row + x;
                    var pixel = pixels[index];
                    int low = Mathf.Min(pixel.r, Mathf.Min(pixel.g, pixel.b));
                    int high = Mathf.Max(pixel.r, Mathf.Max(pixel.g, pixel.b));
                    if (pixel.a < 224 || low < 185 || high - low > 30)
                        continue;

                    if (neighbors.Any(offset => pixels[index + offset].a < 24))
                        paleRim++;
                    else
                        enclosedWhite++;
                }
                Assert.That(paleRim, Is.LessThan(10));
                Assert.That(enclosedWhite, Is.GreaterThan(150));
            }
            finally
            {
                Object.DestroyImmediate(image);
            }
        }

        [TestCase("Idle", 8)]
        [TestCase("Walk", 8)]
        [TestCase("Aim", 6)]
        [TestCase("Shoot", 6)]
        [TestCase("Reload", 8)]
        [TestCase("Hit", 3)]
        [TestCase("Knockdown", 3)]
        [TestCase("GetUp", 4)]
        [TestCase("Death", 4)]
        [TestCase("Jump", 4)]
        [TestCase("Fall", 4)]
        [TestCase("Land", 4)]
        [TestCase("GunBash", 5)]
        public void ClipIncludesEveryFrameAtACommonScaleAndBaseline(string name, int count)
        {
            var clip = Prefab.GetComponent<Animator>().runtimeAnimatorController.animationClips.Single(c => c.name == name);
            var binding = AnimationUtility.GetObjectReferenceCurveBindings(clip).Single();
            var keys = AnimationUtility.GetObjectReferenceCurve(clip, binding);
            var frames = keys.Select(key => key.value).Cast<Sprite>().Distinct().ToArray();
            Assert.That(frames, Has.Length.EqualTo(count));
            Assert.That(AnimationUtility.GetCurveBindings(clip), Is.Empty);
            if (name == "Shoot")
                Assert.That(keys.Single(key => key.value.name == "Shoot_03").time, Is.EqualTo(0.05f).Within(0.01f));

            var texture = new Texture2D(2, 2);
            try
            {
                foreach (var sprite in frames)
                {
                    string path = AssetDatabase.GetAssetPath(sprite);
                    if ((name == "GetUp" || name == "Hit") && sprite.name == "Idle_01")
                        Assert.That(path, Does.Contain("/PirateGunner/Idle/"));
                    else if ((name == "Death" || name == "GetUp") && sprite.name.StartsWith("Knockdown_"))
                        Assert.That(path, Does.Contain("/PirateGunner/Knockdown/"));
                    else if (name == "Hit" && sprite.name.StartsWith("Death_"))
                        Assert.That(path, Does.Contain("/PirateGunner/Death/"));
                    else
                        Assert.That(path, Does.StartWith(Root + "/Art/Characters/PirateGunner/" + name + "/"));
                    var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                    Assert.That(importer.filterMode, Is.EqualTo(FilterMode.Point), path);
                    Assert.That(importer.textureCompression, Is.EqualTo(TextureImporterCompression.Uncompressed), path);
                    Assert.That(sprite.pivot.x, Is.EqualTo(256f).Within(0.01f), path);
                    Assert.That(sprite.pixelsPerUnit, Is.EqualTo(150f), path);
                    Assert.That(sprite.rect.size, Is.EqualTo(new Vector2(512f, 384f)), path);
                    Assert.That(texture.LoadImage(File.ReadAllBytes(path)), Is.True, path);
                    var cleaned = texture.GetPixels32();
                    if (name == "GunBash")
                    {
                        int top = System.Array.FindLastIndex(cleaned, pixel => pixel.a >= 224) / texture.width;
                        int sole = System.Array.FindIndex(cleaned, pixel => pixel.a >= 224) / texture.width;
                        Assert.That(top - sole + 1, Is.InRange(244, 247), path);
                    }
                    if (name == "Death" && sprite.name == "Knockdown_04")
                    {
                        var pixels = cleaned;
                        int left = texture.width;
                        int right = 0;
                        for (int i = 0; i < pixels.Length; i++)
                        {
                            if (pixels[i].a < 48)
                                continue;
                            int x = i % texture.width;
                            left = Mathf.Min(left, x);
                            right = Mathf.Max(right, x);
                        }
                        Assert.That(right - left + 1, Is.InRange(240, 246));
                    }
                    int bottom = System.Array.FindIndex(cleaned, pixel => pixel.a >= 224) / texture.width;
                    if (sprite.name == "Land_04")
                    {
                        // Opaque dust reaches below the right boot in this drawing.
                        bottom = 69;
                        var sole = cleaned[bottom * texture.width + 310];
                        Assert.That(sole.a, Is.GreaterThanOrEqualTo(224), path);
                        Assert.That(sole.r, Is.LessThan(115), path);
                    }
                    Assert.That((bottom - sprite.pivot.y) / sprite.pixelsPerUnit, Is.EqualTo(Prefab.GetComponent<BoxCollider2D>().offset.y - Prefab.GetComponent<BoxCollider2D>().size.y / 2f).Within(name is "Jump" or "Fall" ? 0.035f : 0.007f), path);
                }
            }
            finally
            {
                Object.DestroyImmediate(texture);
            }
        }
    }
}
