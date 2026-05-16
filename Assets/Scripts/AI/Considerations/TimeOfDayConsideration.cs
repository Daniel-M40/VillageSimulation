using Enum;
using Level;
using UnityEngine;

namespace AI.Considerations
{
    [CreateAssetMenu(menuName = "UtilityAI/Considerations/Time Of Day")]
    public class TimeOfDayConsideration : Consideration
    {
        [Header("Time Window (Hours)")]
        [Range(0, 24)] public float startHour;
        [Range(0, 24)] public float endHour;
        public bool wrapsMidnight;

        [Header("Curve Configuration")]
        public ECurvePreset curvePreset = ECurvePreset.Custom;
        public AnimationCurve curve;

        [Header("Outside Window")]
        [Tooltip("Value returned when the current hour is outside the time window. 0 = urgent, 1 = not urgent.")]
        [Range(0f, 1f)] public float outsideWindowValue = 0.9f;

        private const float HoursInDay = 24f;

        private void Reset()
        {
            curve = new AnimationCurve(
                new Keyframe(0f, 0f),
                new Keyframe(1f, 1f)
            );
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (curvePreset != ECurvePreset.Custom)
                ApplyPreset();
        }
#endif

        public override float Evaluate(GoapContext context)
        {
            float currentHour = TimeSystem.Instance?.CurrentHour ?? 0;

            //its not in the time window so return the outside window value (typically not urgent)
            if (!IsInWindow(currentHour))
                return outsideWindowValue;

            float t = GetNormalisedTime(currentHour);
            return Mathf.Clamp01(curve.Evaluate(t));
        }

        private bool IsInWindow(float hour)
        {
            if (!wrapsMidnight)
                return hour >= startHour && hour <= endHour;

            return hour >= startHour || hour <= endHour;
        }

        private float GetNormalisedTime(float hour)
        {
            float length = wrapsMidnight
                ? (HoursInDay - startHour) + endHour
                : endHour - startHour;

            float offset = !wrapsMidnight
                ? hour - startHour
                : hour >= startHour
                    ? hour - startHour
                    : (HoursInDay - startHour) + hour;

            return Mathf.Clamp01(offset / length);
        }

        public void ApplyPreset()
        {
            if (curvePreset == ECurvePreset.Custom) return;

            curve = CurvePresets.GetPreset(curvePreset);
            CurvePresets.SmoothCurve(curve);
        }
    }
}
