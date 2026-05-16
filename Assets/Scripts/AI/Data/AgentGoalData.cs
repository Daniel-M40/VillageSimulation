using AI.Considerations;
using Components.Traits;
using JetBrains.Annotations;
using Level.World.Level;
using UnityEngine;

namespace AI.Data
{
    [CreateAssetMenu(menuName = "GOAP/Agent Goal")]
    public class AgentGoalData : ScriptableObject
    {
        [Header("Goal Info")] public string goalName;

        [Header("Classification")]
        public EGoalCategory goalCategory;
        
        [Header("Utility AI")] [Tooltip("How important is this goal? (Uses Utility AI Consideration)")]
        public Consideration consideration;

        [Header("GOAP Relationships")] [Tooltip("The belief state this goal wants to achieve")]
        public StringKey desiredEffectBeliefKey;

        [Header("Trait Gate")]
        [CanBeNull] public TraitData requiredTrait;
        
        [Header("Goal Cooldown")]
        [Tooltip("No cooldown if set to 0, otherwise the goal will have a cooldown " +
                 "in seconds before being able to be completed by the agent")]
        public float cooldownSeconds;

        [Header("Debug Config")] [Tooltip("Log Utility value when evaluating goal priority")]
        public bool debugEvaluationLog;

        [Header("Editor Visualization")] [TextArea(3, 5)]
        public string description;
    }
}