using AI.Data;
using Enum;
using UnityEngine;
using UnityUtils;

namespace AI.Considerations
{
    [CreateAssetMenu(menuName = "UtilityAI/Considerations/InRangeConsideration")]
    public class InRangeConsideration : Consideration
    {
        public float maxDistance = 10f;
        public float maxAngle = 360f;
        public StringKey targetTag;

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

        public override float Evaluate(GoapContext context)
        {
            if (!context.smartObjectSensor.targetTags.Contains(targetTag)) context.smartObjectSensor.targetTags.Add(targetTag);

            var targetTransform = context.smartObjectSensor.GetClosestObjectOfType(targetTag).Transform;
            if (!targetTransform) return 0f;

            var agentTransform = context.Agent.transform;

            var isInRange = agentTransform.InRangeOf(targetTransform, maxDistance, maxAngle);
            if (!isInRange) return 0f;

            var directionToTarget = targetTransform.position - agentTransform.position;
            var distanceToTarget = directionToTarget.With(y: 0).magnitude;

            var normalisedDistance = Mathf.Clamp01(distanceToTarget / maxDistance);

            var utility = curve.Evaluate(normalisedDistance);
            return Mathf.Clamp01(utility);
        }
    }
}