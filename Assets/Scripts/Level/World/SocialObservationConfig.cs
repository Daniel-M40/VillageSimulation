using UnityEngine;

namespace Level.World
{
    [CreateAssetMenu(menuName = "Config/Social Observation Config")]
    public class SocialObservationConfig : ScriptableObject
    {
        [Header("Base Opinion Deltas")]
        [Tooltip("Opinion gained when observing compliant work")]
        public float compliantWorkOpinion = 5f;

        [Tooltip("Opinion lost when observing slacking")]
        public float slackingWorkOpinion = -10f;

        public float survivalOpinion = 0f;
        public float leisureOpinion = 0f;
        public float socialOpinion = 2f;
        public float restOpinion = 0f;

        [Tooltip("Opinion lost when observing someone stealing")]
        public float stealingOpinion = -25f;

        [Header("Death Observation")]
        [Tooltip("Direct mood hit for witnessing a death")]
        public float deathWitnessedMoodHit = -15f;

        [Tooltip("Radius within which agents observe a death")]
        public float deathWitnessedRadius = 12f;

        [Header("Critical Event Amplification")]
        [Tooltip("Multiplier for negative judgments during crises")]
        [Range(1f, 5f)]
        public float criticalEventPenaltyMultiplier = 2f;

        [Tooltip("Hours after critical event to apply amplification")]
        [Range(0f, 24f)]
        public float criticalEventWindowHours = 4f;

        [Header("Familiarity")]
        public float familiarityPerObservation = 1f;

        [Header("Mood Impact")]
        [Range(0f, 1f)]
        public float opinionToMoodRatio = 0.1f;
    }
}
