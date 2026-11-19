using Game.Cameras;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public class FollowCamera2DTests
    {
        [TestCase(10f, 11f, 10f)]
        [TestCase(10f, 13f, 11.5f)]
        [TestCase(10f, 7f, 8.5f)]
        public void TrackingMovesTheGoalOnlyOutsideTheDeadZone(float center, float focus, float expected)
        {
            Assert.That(FollowCamera2D.TrackAxis(center, focus, 1.5f), Is.EqualTo(expected));
        }

        [TestCase(-50f, -50f, -2f, 0.2f)]
        [TestCase(100f, 50f, 28f, 2.2f)]
        public void ClampKeepsBothSidesOfTheViewportInsideTheWorld(
            float x, float y, float expectedX, float expectedY)
        {
            var bounds = new Rect(-10f, -4.8f, 46f, 12f);
            var clamped = FollowCamera2D.ClampCenter(new Vector2(x, y), bounds, new Vector2(8f, 5f));
            Assert.That(clamped.x, Is.EqualTo(expectedX).Within(0.001f));
            Assert.That(clamped.y, Is.EqualTo(expectedY).Within(0.001f));
        }
    }
}
