using AI.Data;
using Components.Relationship;
using Enum;
using UnityEngine;

namespace AI.Considerations
{
    [CreateAssetMenu(menuName = "UtilityAI/Considerations/SocialRelationshipConsideration")]
    public class SocialRelationshipConsideration : Consideration
    {
        [Header("Interaction Type")]
        public ESocialInteractionType interactionType;

        [Header("Trait Bias Key")]
        public StringKey traitBiasKey;

        [Header("Weights")]
        [Range(0f, 1f)]
        [Tooltip("1 = opinion only, 0 = familiarity only.")]
        public float opinionWeight = 0.6f;

        [Header("Curve Configuration")]
        public ECurvePreset curvePreset = ECurvePreset.Custom;

        [Tooltip("Maps raw score (0-1) to final utility (0-1)")]
        public AnimationCurve curve;

        private void Reset()
        {
            curve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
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
            var relationships = context.Agent.GetComponent<RelationshipComponent>();
            if (relationships == null) return 0f;

            var nearbyAgents = context.agentSensor.GetNearbyAgents();
            if (nearbyAgents == null || nearbyAgents.Count == 0)
                return 0f;

            float bestScore = 0f;
            GoapAgent bestAgent = null;

            foreach (var agent in nearbyAgents)
            {
                float opinion = relationships.GetOpinion(agent.EntityName);
                float familiarity = relationships.GetFamiliarity(agent.EntityName);

                float raw = CalculateRawScore(opinion, familiarity);

                if (raw > bestScore)
                {
                    bestScore = raw;
                    bestAgent = agent;
                }
            }

            if (bestAgent == null)
                return 0f;

            context.SetData("social_target", bestAgent);

            float curved = curve.Evaluate(bestScore);

            var traits = context.Agent.GetTraitComponent();
            float bias = traits?.GetConsiderationBias(traitBiasKey) ?? 0f;

            return Mathf.Clamp01(curved + bias);
        }

        /// <summary>
        /// Returns 0-1 where 1 = strong desire.
        /// </summary>
        private float CalculateRawScore(float opinion, float familiarity)
        {
            float normOpinion = Mathf.Clamp01((opinion + 100f) / 200f);
            float normFamiliarity = Mathf.Clamp01(familiarity / 100f);

            float familiarityWeight = 1f - opinionWeight;

            switch (interactionType)
            {
                case ESocialInteractionType.Cooperation:
                {
                    // Want: like + familiarity
                    float like = normOpinion;

                    float cooperation =
                        like * opinionWeight +
                        normFamiliarity * familiarityWeight;

                    return cooperation;
                }

                case ESocialInteractionType.Conflict:
                {
                    // Want: dislike + familiarity
                    float dislike = 1f - normOpinion;

                    float conflict =
                        dislike * opinionWeight +
                        normFamiliarity * familiarityWeight;

                    return conflict;
                }

                case ESocialInteractionType.Curious:
                {
                    // Want: novelty (low familiarity)
                    float novelty = 1f - normFamiliarity;

                    // Slight safety modifier
                    float safety = Mathf.Lerp(0.3f, 1f, normOpinion);

                    float curiosity = novelty * 0.8f + safety * 0.2f;

                    return curiosity;
                }

                default:
                    return 0f;
            }
        }

        public void ApplyPreset()
        {
            if (curvePreset == ECurvePreset.Custom) return;

            curve = CurvePresets.GetPreset(curvePreset);
            CurvePresets.SmoothCurve(curve);
        }
    }

    public enum ESocialInteractionType
    {
        Cooperation,
        Conflict,
        Curious
    }
}
