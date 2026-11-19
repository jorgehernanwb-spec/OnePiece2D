using System.Linq;
using Game.Combat;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Tests.EditMode
{
    public class NormalCombatTests
    {
        [TestCase("JJJ", ComboFinisher.Punch)]
        [TestCase("JJK", ComboFinisher.FrontKick)]
        [TestCase("JKJ", ComboFinisher.ExtendedPunch)]
        [TestCase("JKK", ComboFinisher.Sweep)]
        [TestCase("KJJ", ComboFinisher.Punch)]
        [TestCase("KJK", ComboFinisher.FrontKick)]
        [TestCase("KKJ", ComboFinisher.ExtendedPunch)]
        [TestCase("KKK", ComboFinisher.Sweep)]
        public void EveryThreeButtonSequenceHasAFinisher(string keys, ComboFinisher expected)
        {
            var combo = new ComboSequence();
            for (int i = 0; i < keys.Length; i++)
            {
                var key = keys[i] == 'J' ? AttackButton.Punch : AttackButton.Kick;
                Assert.That(combo.Advance(key, i * 0.25, 0.55),
                    Is.EqualTo(i == 2 ? expected : ComboFinisher.None));
            }

            Assert.That(combo.Advance(AttackButton.Kick, 0.8, 0.55), Is.EqualTo(ComboFinisher.None));
            Assert.That(combo.Count, Is.EqualTo(1));
        }

        [Test]
        public void WaitingPastTheLinkWindowStartsANewChain()
        {
            var combo = new ComboSequence();
            combo.Advance(AttackButton.Punch, 0, 0.55);
            combo.Advance(AttackButton.Punch, 0.25, 0.55);
            Assert.That(combo.Advance(AttackButton.Kick, 0.81, 0.55), Is.EqualTo(ComboFinisher.None));
            Assert.That(combo.Count, Is.EqualTo(1));
        }

        [Test]
        public void BufferKeepsLatestButtonUntilItsDeadline()
        {
            var buffer = new AttackBuffer();
            buffer.Queue(AttackButton.Punch, 0, 0.12);
            buffer.Queue(AttackButton.Kick, 0.1, 0.12);
            Assert.That(buffer.TryPeek(0.21, out var button), Is.True);
            Assert.That(button, Is.EqualTo(AttackButton.Kick));
            Assert.That(buffer.TryPeek(0.23, out _), Is.False);

            buffer.Queue(AttackButton.Punch, 1, 0.12);
            buffer.Clear();
            Assert.That(buffer.TryPeek(1, out _), Is.False);
        }

        [TestCase("PunchA", 4)]
        [TestCase("PunchB", 4)]
        [TestCase("Kick", 4)]
        [TestCase("Sweep", 5)]
        [TestCase("AirKick", 5)]
        [TestCase("CrouchPunch", 4)]
        [TestCase("CrouchKick", 4)]
        public void AttackFramesHaveEqualTimeAndUseConsistentSpriteImport(string name, int count)
        {
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(
                $"Assets/_Game/Animations/Luffy/Luffy_Attack_{name}.anim");
            Assert.That(clip, Is.Not.Null);
            Assert.That(clip.length, Is.EqualTo(count * 0.1f).Within(0.001f));
            Assert.That(clip.isLooping, Is.False);
            var binding = AnimationUtility.GetObjectReferenceCurveBindings(clip).Single();
            Assert.That(binding.path, Is.EqualTo("Visual"));
            var frames = AnimationUtility.GetObjectReferenceCurve(clip, binding);
            Assert.That(frames, Has.Length.EqualTo(count));
            for (int i = 0; i < count; i++)
            {
                Assert.That(frames[i].time, Is.EqualTo(i * 0.1f).Within(0.001f));
                var sprite = (Sprite)frames[i].value;
                var path = AssetDatabase.GetAssetPath(sprite);
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                Assert.That(sprite.pixelsPerUnit, Is.EqualTo(192f), path);
                Assert.That(sprite.pivot.x, Is.EqualTo(sprite.rect.width * 0.5f).Within(0.05f), path);
                Assert.That(importer.spriteImportMode, Is.EqualTo(SpriteImportMode.Single), path);
                Assert.That(importer.filterMode, Is.EqualTo(FilterMode.Bilinear), path);
                Assert.That(importer.textureCompression, Is.EqualTo(TextureImporterCompression.Uncompressed), path);
            }
        }

        [TestCase(0.35f, 0.35f)]
        [TestCase(1.2f, 1.2f)]
        [TestCase(5f, 1.85f)]
        [TestCase(-0.1f, 0f)]
        [TestCase(null, 1.85f)]
        public void ElasticReachStopsAtTheSurfaceOrMaximum(float? distance, float expected)
        {
            Assert.That(ElasticAirKick.LimitReach(1.85f, distance), Is.EqualTo(expected).Within(0.001f));
        }

        [TestCase("02")]
        [TestCase("06")]
        public void CombatAirPoseKeepsAComparableVisibleHeight(string frame)
        {
            const string root = "Assets/_Game/Art/Characters/Luffy/Combat";
            float standing = VisibleWorldHeight(root + "/CombatIdle/Luffy_CombatIdle_01.png");
            float airborne = VisibleWorldHeight(root + $"/CombatWalk/Luffy_CombatWalk_{frame}.png");
            Assert.That(airborne / standing, Is.InRange(0.90f, 1.10f));
        }

        private static float VisibleWorldHeight(string path)
        {
            var image = new Texture2D(2, 2);
            try
            {
                Assert.That(image.LoadImage(System.IO.File.ReadAllBytes(path)), Is.True);
                var pixels = image.GetPixels32();
                int first = System.Array.FindIndex(pixels, pixel => pixel.a >= 128);
                int last = System.Array.FindLastIndex(pixels, pixel => pixel.a >= 128);
                var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                return (last / image.width - first / image.width + 1) / sprite.pixelsPerUnit;
            }
            finally
            {
                Object.DestroyImmediate(image);
            }
        }

        [TestCase("Attack", "<Keyboard>/j")]
        [TestCase("Kick", "<Keyboard>/k")]
        public void AttackButtonsAreConfigured(string actionName, string path)
        {
            var action = InputSystem.actions.FindAction($"Player/{actionName}", throwIfNotFound: true);
            Assert.That(action.type, Is.EqualTo(InputActionType.Button));
            Assert.That(action.bindings.Any(binding => binding.path == path), Is.True);
        }
    }
}
