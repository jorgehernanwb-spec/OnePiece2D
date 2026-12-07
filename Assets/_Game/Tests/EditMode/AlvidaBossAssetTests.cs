using System.Linq;
using Game.Combat;
using Game.Enemies;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace Game.Tests.EditMode
{
    public sealed class AlvidaBossAssetTests
    {
        [Test]
        public void IsolatedBossHasConfigurableHealthAndPhaseSettings()
        {
            var scene = EditorSceneManager.OpenPreviewScene("Assets/_Game/Scenes/AlvidaCombatPreview.unity");
            try
            {
                var boss = scene.GetRootGameObjects().Select(root => root.GetComponent<AlvidaBoss>())
                    .Single(component => component != null);
                var settings = new SerializedObject(boss);
                Assert.That(boss.MaximumHealth, Is.EqualTo(750f));
                Assert.That(boss.VulnerableHealth, Is.EqualTo(1f));
                Assert.That(boss.Team, Is.EqualTo(CombatTeam.Pirate));
                Assert.That(settings.FindProperty("phase2TransitionSeconds").floatValue, Is.EqualTo(0.6f));
                Assert.That(settings.FindProperty("phase2HeavyRecoveryScale").floatValue, Is.EqualTo(0.8f));

                settings.FindProperty("maximumHealth").floatValue = 200f;
                settings.FindProperty("vulnerableHealth").floatValue = 12f;
                settings.ApplyModifiedPropertiesWithoutUndo();
                Assert.That(boss.MaximumHealth, Is.EqualTo(200f));
                Assert.That(boss.VulnerableHealth, Is.EqualTo(12f));
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        [Test]
        public void BazookaDeliveryKeepsExistingDeliveryValuesStable()
        {
            Assert.That((int)HitDelivery.Standard, Is.EqualTo(0));
            Assert.That((int)HitDelivery.Sword, Is.EqualTo(1));
            Assert.That((int)HitDelivery.ElasticAirKick, Is.EqualTo(2));
            Assert.That((int)HitDelivery.PiratePunch, Is.EqualTo(3));
            Assert.That((int)HitDelivery.Bazooka, Is.EqualTo(4));
        }
    }
}
