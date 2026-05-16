using AI.Data;
using Enum;
using UnityEngine;

namespace AI.Considerations
{
    [CreateAssetMenu(menuName = "UtilityAI/Considerations/CurveConsideration")]
    public class CurveConsideration : Consideration
    {
        [Header("Context Configuration")] public StringKey contextKey;

        [Header("Curve Configuration")] [Tooltip("Select a preset curve or use Custom to define your own")]
        public ECurvePreset curvePreset = ECurvePreset.Custom;

        [Tooltip("Response curve mapping normalized input (0-1) to utility (0-1)")]
        public AnimationCurve curve;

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
            if (curvePreset != ECurvePreset.Custom) ApplyPreset();
        }
#endif

        public override float Evaluate(GoapContext context)
        {
            var inputValue = context.GetData<float>(contextKey.name);
            var utility = curve.Evaluate(inputValue);

            var traits = context.Agent.GetTraitComponent();
            var bias = traits?.GetConsiderationBias(contextKey) ?? 0f;

            return Mathf.Clamp01(utility + bias);
        }

        /// <summary>
        ///     Apply the selected preset to the curve.
        /// </summary>
        public void ApplyPreset()
        {
            if (curvePreset != ECurvePreset.Custom)
            {
                curve = CurvePresets.GetPreset(curvePreset);
                CurvePresets.SmoothCurve(curve);
            }
        }
    }
}