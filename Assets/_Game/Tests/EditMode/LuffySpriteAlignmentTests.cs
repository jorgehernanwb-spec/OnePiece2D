using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public class LuffySpriteAlignmentTests
    {
        [TestCase("Idle", 4)]
        [TestCase("walk", 8)]
        public void ImportedFramesShareTheSameVisibleFeetLine(string animationFolder, int expectedCount)
        {
            var folder = $"Assets/_Game/Art/Characters/Luffy/{animationFolder}";
            var paths = AssetDatabase.FindAssets("t:Texture2D", new[] { folder })
                .Select(AssetDatabase.GUIDToAssetPath).ToArray();
            Assert.That(paths, Has.Length.EqualTo(expectedCount));

            var pixels = new Texture2D(2, 2);
            try
            {
                foreach (string path in paths)
                {
                    var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                    Assert.That(pixels.LoadImage(File.ReadAllBytes(path)), Is.True, path);
                    var colors = pixels.GetPixels32();
                    int firstVisiblePixel = System.Array.FindIndex(colors, pixel => pixel.a >= 128);
                    Assert.That(firstVisiblePixel, Is.GreaterThanOrEqualTo(0), path);
                    int feetRow = firstVisiblePixel / pixels.width;
                    float feetY = (feetRow - sprite.pivot.y) / sprite.pixelsPerUnit;
                    Assert.That(feetY, Is.EqualTo(27f / 192f).Within(0.001f), path);
                }
            }
            finally
            {
                Object.DestroyImmediate(pixels);
            }
        }

        [TestCase("Crouch", 4)]
        [TestCase("Jump", 4)]
        [TestCase("Fall", 3)]
        [TestCase("Land", 3)]
        public void NewFramesUseUncompressedSingleSpritesWithFootPivots(string animationFolder, int expectedCount)
        {
            var folder = $"Assets/_Game/Art/Characters/Luffy/{animationFolder}";
            var paths = AssetDatabase.FindAssets("t:Texture2D", new[] { folder })
                .Select(AssetDatabase.GUIDToAssetPath).ToArray();
            Assert.That(paths, Has.Length.EqualTo(expectedCount));

            var image = new Texture2D(2, 2);
            try
            {
                foreach (string path in paths)
                {
                    var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                    var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                    Assert.That(importer.spriteImportMode, Is.EqualTo(SpriteImportMode.Single), path);
                    Assert.That(importer.filterMode, Is.EqualTo(FilterMode.Bilinear), path);
                    Assert.That(importer.textureCompression, Is.EqualTo(TextureImporterCompression.Uncompressed), path);
                    Assert.That(sprite.pixelsPerUnit, Is.EqualTo(192f), path);
                    Assert.That(image.LoadImage(File.ReadAllBytes(path)), Is.True, path);
                    int firstVisible = System.Array.FindIndex(image.GetPixels32(), pixel => pixel.a >= 128);
                    Assert.That(firstVisible, Is.GreaterThanOrEqualTo(0), path);
                    Assert.That(sprite.pivot.x, Is.EqualTo(image.width * 0.5f).Within(0.05f), path);
                    Assert.That(sprite.pivot.y, Is.EqualTo(firstVisible / image.width).Within(0.05f), path);
                }
            }
            finally
            {
                Object.DestroyImmediate(image);
            }
        }
    }
}
