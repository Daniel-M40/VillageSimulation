using UnityEngine;

namespace Level.World
{
    /// <summary>
    /// Configuration for controlled emergence experiments.
    /// Toggle social subsystems on/off to compare control vs experimental runs.
    /// Create two asset instances: Experiment_Control (all OFF) and Experiment_Social (all ON).
    /// </summary>
    [CreateAssetMenu(menuName = "Config/Experiment Config")]
    public class ExperimentConfig : ScriptableObject
    {
        [Header("Social System Toggles")]
        [Tooltip("When OFF, HandleAgentObserved skips entirely — agents never form opinions from watching others")]
        public bool socialObservationEnabled = true;

        [Tooltip("When OFF, RelationshipEffects block in CompleteAction is skipped — Cooperate/Argue don't modify opinion")]
        public bool relationshipEffectsEnabled = true;

        [Tooltip("When OFF, GetObservationReaction returns neutral (1.0, 0.0) — all agents react identically")]
        public bool traitObservationBiasEnabled = true;

        [Tooltip("When OFF, social goals (Cooperate/Argue/Complain) are excluded from the goal set")]
        public bool socialGoalsEnabled = true;

        [Tooltip("When OFF, criticalEventPenaltyMultiplier is forced to 1.0 — crises don't amplify social judgment")]
        public bool criticalEventAmplification = true;

        [Header("Run Configuration")]
        [Tooltip("Seed for deterministic world generation — use the same seed for control and experimental")]
        public int seed;

        [Tooltip("How many in-game days to simulate per run")]
        public int simulationDays = 7;

        [Tooltip("Folder name suffix for CSV output organisation")]
        public string outputFolderName = "run_default";

        [Tooltip("Quick toggle: set all social systems OFF for control run")]
        [ContextMenu("Set Control (All Social OFF)")]
        public void SetControl()
        {
            socialObservationEnabled = false;
            relationshipEffectsEnabled = false;
            traitObservationBiasEnabled = false;
            socialGoalsEnabled = false;
            criticalEventAmplification = false;
#if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(this);
#endif
        }

        [ContextMenu("Set Experimental (All Social ON)")]
        public void SetExperimental()
        {
            socialObservationEnabled = true;
            relationshipEffectsEnabled = true;
            traitObservationBiasEnabled = true;
            socialGoalsEnabled = true;
            criticalEventAmplification = true;
#if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(this);
#endif
        }

        /// <summary>
        /// Returns a summary string for logging which toggles are active.
        /// </summary>
        public string GetToggleSummary()
        {
            return $"Observation={socialObservationEnabled}, " +
                   $"RelEffects={relationshipEffectsEnabled}, " +
                   $"TraitBias={traitObservationBiasEnabled}, " +
                   $"SocialGoals={socialGoalsEnabled}, " +
                   $"CriticalAmp={criticalEventAmplification}";
        }
    }
}