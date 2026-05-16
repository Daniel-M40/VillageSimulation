using Enum;
using UnityEngine;

namespace AI.Considerations
{
    /// <summary>
    ///     Utility class for generating preset animation curves for stats
    ///     in the -100 to 100 range.
    /// </summary>
    public static class CurvePresets
    {
        /// <summary>
        ///     Get a preset animation curve based on the type.
        /// </summary>
        public static AnimationCurve GetPreset(ECurvePreset preset)
        {
            return preset switch
            {
                ECurvePreset.Linear => Linear(),
                ECurvePreset.Hunger => Hunger(),
                ECurvePreset.Health => Health(),
                ECurvePreset.Mood => Mood(),
                ECurvePreset.Fatigue => Fatigue(),
                ECurvePreset.InverseLinear => InverseLinear(),
                ECurvePreset.Exponential => Exponential(),
                ECurvePreset.Logarithmic => Logarithmic(),
                
                // Time of Day
                ECurvePreset.TimeAny => TimeAny(),
                ECurvePreset.TimeDayActive => TimeDayActive(),
                ECurvePreset.TimeNightActive => TimeNightActive(),
                ECurvePreset.TimeDayBias => TimeDayBias(),
                ECurvePreset.TimeNightBias => TimeNightBias(),
                
                ECurvePreset.Custom => Linear(), // Default to linear for custom
                _ => Linear()
            };
        }


        /// <summary>
        ///     Simple linear mapping: 0 → 0, 1 → 1
        /// </summary>
        private static AnimationCurve Linear()
        {
            return new AnimationCurve(
                new Keyframe(0f, 0f),
                new Keyframe(1f, 1f)
            );
        }

        /// <summary>
        ///     Inverse linear: 0 → 1, 1 → 0
        ///     Useful for "pain" or "danger" curves where low values are bad
        /// </summary>
        private static AnimationCurve InverseLinear()
        {
            return new AnimationCurve(
                new Keyframe(0f, 1f),
                new Keyframe(1f, 0f)
            );
        }

        /// <summary>
        ///     Hunger curve: Stable at high values, steep decline near starvation.
        ///     0 (starving) → 0, 1 (full) → 1
        ///     Drops faster past midpoint, plummets near zero
        /// </summary>
        private static AnimationCurve Hunger()
        {
            return new AnimationCurve(
                new Keyframe(0f, 0f), // starving
                new Keyframe(0.25f, 0.2f),
                new Keyframe(0.5f, 0.5f), // neutral
                new Keyframe(0.75f, 0.85f),
                new Keyframe(1f, 1f) // full
            );
        }

        /// <summary>
        ///     Health curve: Very sensitive at low values, slow improvement at high values.
        ///     Low stats hurt health more than high stats help it.
        ///     0 (dead) → 0, 1 (perfect health) → 1
        /// </summary>
        private static AnimationCurve Health()
        {
            return new AnimationCurve(
                new Keyframe(0f, 0f), // dead
                new Keyframe(0.25f, 0.15f),
                new Keyframe(0.5f, 0.5f), // stable
                new Keyframe(0.75f, 0.75f),
                new Keyframe(1f, 1f) // perfect health
            );
        }

        /// <summary>
        ///     Mood curve: Smooth variation, more forgiving than health.
        ///     Mostly linear with mild exponential rise.
        ///     0 (miserable) → 0, 1 (very happy) → 1
        /// </summary>
        private static AnimationCurve Mood()
        {
            return new AnimationCurve(
                new Keyframe(0f, 0f), // miserable
                new Keyframe(0.4f, 0.3f),
                new Keyframe(0.5f, 0.5f), // neutral
                new Keyframe(0.75f, 0.8f),
                new Keyframe(1f, 1f) // very happy
            );
        }

        /// <summary>
        ///     Fatigue curve: Steep decline near zero, sharp drop when tired.
        ///     0 (collapsed) → 0, 1 (fully rested) → 1
        /// </summary>
        private static AnimationCurve Fatigue()
        {
            return new AnimationCurve(
                new Keyframe(0f, 0f), // collapsed
                new Keyframe(0.3f, 0.2f),
                new Keyframe(0.5f, 0.5f), // normally tired
                new Keyframe(0.8f, 0.85f),
                new Keyframe(1f, 1f) // fully rested
            );
        }

        /// <summary>
        ///     Exponential curve: Slow start, rapid increase at high values.
        ///     Good for rewards or bonuses.
        /// </summary>
        private static AnimationCurve Exponential()
        {
            return new AnimationCurve(
                new Keyframe(0f, 0f),
                new Keyframe(0.25f, 0.05f),
                new Keyframe(0.5f, 0.25f),
                new Keyframe(0.75f, 0.6f),
                new Keyframe(1f, 1f)
            );
        }

        /// <summary>
        ///     Logarithmic curve: Rapid increase at start, plateaus at high values.
        ///     Good for diminishing returns.
        /// </summary>
        private static AnimationCurve Logarithmic()
        {
            return new AnimationCurve(
                new Keyframe(0f, 0f),
                new Keyframe(0.25f, 0.4f),
                new Keyframe(0.5f, 0.75f),
                new Keyframe(0.75f, 0.95f),
                new Keyframe(1f, 1f)
            );
        }

        private static AnimationCurve TimeAny()
        {
            return new AnimationCurve(
                new Keyframe(0f, 0.3f),
                new Keyframe(0.25f,0.2f),
                new Keyframe(0.5f, 0f),
                new Keyframe(0.75f,0.2f),
                new Keyframe(1f,   0.3f)
            );
        }


        private static AnimationCurve TimeDayActive()
        {
            return new AnimationCurve(
                new Keyframe(0f, 0.9f), // midnight
                new Keyframe(0.25f,0.6f), // morning
                new Keyframe(0.5f, 0f),   // noon
                new Keyframe(0.75f,0.3f), // evening
                new Keyframe(1f,   0.9f)  // night
            );
        }

        private static AnimationCurve TimeNightActive()
        {
            return new AnimationCurve(
                new Keyframe(0f, 0f),   // midnight
                new Keyframe(0.25f,0.6f),
                new Keyframe(0.5f, 0.9f), // noon
                new Keyframe(0.75f,0.4f),
                new Keyframe(1f,   0f)
            );
        }

        private static AnimationCurve TimeDayBias()
        {
            return new AnimationCurve(
                new Keyframe(0f, 0.6f),
                new Keyframe(0.25f,0.3f),
                new Keyframe(0.5f, 0f),
                new Keyframe(0.75f,0.2f),
                new Keyframe(1f,   0.6f)
            );
        }

        
        private static AnimationCurve TimeNightBias()
        {
            return new AnimationCurve(
                new Keyframe(0f, 0f),
                new Keyframe(0.25f,0.4f),
                new Keyframe(0.5f, 0.6f),
                new Keyframe(0.75f,0.3f),
                new Keyframe(1f,   0f)
            );
        }

        

        /// <summary>
        ///     Apply smooth auto tangents to all keyframes in the curve.
        /// </summary>
        public static void SmoothCurve(AnimationCurve curve)
        {
            for (var i = 0; i < curve.keys.Length; i++) curve.SmoothTangents(i, 0f);
        }
    }
}