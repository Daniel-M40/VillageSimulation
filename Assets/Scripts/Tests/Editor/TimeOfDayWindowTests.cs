using NUnit.Framework;
using UnityEngine;

namespace Tests.Editor
{
    public class TimeOfDayWindowTests
    {
        private static bool IsInWindow(float hour, float start, float end, bool wrapsMidnight)
        {
            if (!wrapsMidnight)
                return hour >= start && hour <= end;
            return hour >= start || hour <= end;
        }

        private static float GetNormalisedTime(float hour, float start, float end, bool wrapsMidnight)
        {
            float length = wrapsMidnight
                ? (24f - start) + end
                : end - start;

            float offset = !wrapsMidnight
                ? hour - start
                : hour >= start
                    ? hour - start
                    : (24f - start) + hour;

            return Mathf.Clamp01(offset / length);
        }

        [Test]
        public void DayWindow_HourInside_ReturnsTrue()
        {
            Assert.IsTrue(IsInWindow(12f, 8f, 18f, false));
        }

        [Test]
        public void DayWindow_HourOutside_ReturnsFalse()
        {
            Assert.IsFalse(IsInWindow(22f, 8f, 18f, false));
            Assert.IsFalse(IsInWindow(5f, 8f, 18f, false));
        }

        [Test]
        public void NightWindow_WrapsCorrectly()
        {
            Assert.IsTrue(IsInWindow(23f, 22f, 6f, true));
            Assert.IsTrue(IsInWindow(2f, 22f, 6f, true));
            Assert.IsTrue(IsInWindow(6f, 22f, 6f, true));
            Assert.IsFalse(IsInWindow(12f, 22f, 6f, true));
        }

        [Test]
        public void NormalisedTime_MidpointOfDayWindow()
        {
            float t = GetNormalisedTime(13f, 8f, 18f, false);
            Assert.AreEqual(0.5f, t, 0.001f);
        }

        [Test]
        public void NormalisedTime_StartOfWindow()
        {
            float t = GetNormalisedTime(8f, 8f, 18f, false);
            Assert.AreEqual(0f, t, 0.001f);
        }

        [Test]
        public void NormalisedTime_EndOfWindow()
        {
            float t = GetNormalisedTime(18f, 8f, 18f, false);
            Assert.AreEqual(1f, t, 0.001f);
        }

        [Test]
        public void NormalisedTime_WrappedMidnight()
        {
            float t = GetNormalisedTime(2f, 22f, 6f, true);
            Assert.AreEqual(0.5f, t, 0.001f);
        }

        [Test]
        public void NormalisedTime_WrappedBeforeMidnight()
        {
            float t = GetNormalisedTime(23f, 22f, 6f, true);
            Assert.AreEqual(0.125f, t, 0.001f);
        }
    }
}