using Game.Player;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public class DeathTimelineTests
    {
        [TestCase(false)]
        [TestCase(true)]
        public void TimelineIsUniqueWaitsForSupportAndBranchesAfterFade(bool final)
        {
            var timeline = new DeathTimeline();
            Assert.That(timeline.Begin(final), Is.True);
            Assert.That(timeline.Stage, Is.EqualTo(DeathStage.Hit));
            Assert.That(timeline.Begin(!final), Is.False);
            timeline.Advance(0.18f, 0.18f);
            Assert.That(timeline.Stage, Is.EqualTo(DeathStage.Fall));
            timeline.AdvanceFall(0.75f, 0.55f, supported: false);
            Assert.That(timeline.Stage, Is.EqualTo(DeathStage.Fall));
            Assert.That(timeline.Progress(0.55f), Is.LessThan(0.6f));
            timeline.AdvanceFall(0.55f, 0.55f, supported: true);
            Assert.That(timeline.Stage, Is.EqualTo(DeathStage.Hold));
            timeline.Advance(0.9f, 1f);
            Assert.That(timeline.Stage, Is.EqualTo(DeathStage.Hold));
            timeline.Advance(0.11f, 1f);
            Assert.That(timeline.Stage, Is.EqualTo(DeathStage.FadeOut));
            timeline.Advance(0.3f, 0.3f);
            Assert.That(timeline.Stage, Is.EqualTo(final ? DeathStage.Complete : DeathStage.RespawnSupport));
            if (!final)
            {
                timeline.Advance(0.3f, 0.04f, ready: false);
                Assert.That(timeline.Stage, Is.EqualTo(DeathStage.RespawnSupport));
                timeline.Advance(0f, 0.04f);
                Assert.That(timeline.Stage, Is.EqualTo(DeathStage.Reveal));
            }
            timeline.Advance(0.3f, 0.3f);
            Assert.That(timeline.Stage, Is.EqualTo(DeathStage.Complete));
        }

        [TestCase("DeathHit", 3)]
        [TestCase("DeathFall", 5)]
        [TestCase("DeathIdle", 2)]
        [TestCase("Respawn", 4)]
        public void DrawnFramesUseTheirOwnVisibleFloorPivotAndOrderedClipReferences(string state, int count)
        {
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(
                $"Assets/_Game/Animations/Luffy/Luffy_{state}.anim");
            var binding = AnimationUtility.GetObjectReferenceCurveBindings(clip)[0];
            Assert.That(binding.path, Is.EqualTo("Visual"));
            var frames = AnimationUtility.GetObjectReferenceCurve(clip, binding);
            Assert.That(frames, Has.Length.EqualTo(count));
            Assert.That(clip.isLooping, Is.False);

            var pixels = new Texture2D(2, 2);
            try
            {
                for (int i = 0; i < frames.Length; i++)
                {
                    var sprite = (Sprite)frames[i].value;
                    Assert.That(sprite.name, Is.EqualTo($"Luffy_{state}_{i + 1:00}"));
                    string path = AssetDatabase.GetAssetPath(sprite);
                    Assert.That(path, Does.Contain($"/Death/{state}/"));
                    var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                    Assert.That(importer.spriteImportMode, Is.EqualTo(SpriteImportMode.Single));
                    Assert.That(importer.textureCompression, Is.EqualTo(TextureImporterCompression.Uncompressed));
                    Assert.That(importer.filterMode, Is.EqualTo(FilterMode.Bilinear));
                    Assert.That(sprite.pixelsPerUnit, Is.EqualTo(192f));
                    Assert.That(pixels.LoadImage(System.IO.File.ReadAllBytes(path)), Is.True);
                    int first = System.Array.FindIndex(pixels.GetPixels32(), value => value.a >= 128);
                    Assert.That(sprite.pivot.y, Is.EqualTo(first / pixels.width).Within(0.05f), path);
                    Assert.That(sprite.pivot.x, Is.EqualTo(256f).Within(0.05f), path);
                }
            }
            finally
            {
                Object.DestroyImmediate(pixels);
            }
        }
    }
}
