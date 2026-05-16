using System;
using System.Collections.Generic;
using AI.Data;
using Components.Traits;
using JetBrains.Annotations;
using UnityEngine;

namespace Components.Blackboard.Stats.StatCondition
{
    [CreateAssetMenu(menuName = "AI/Stat Condition Trigger")]
    public class StatConditionTrigger : ScriptableObject
    {
        public string triggerName;
    
        [Header("Conditions (ALL must be true)")]
        public List<StatThreshold> conditions = new();
    
        [Header("Outcome")]
        [Tooltip("optional - grant a trait")]
        [CanBeNull] public TraitData traitToGrant;
        
        [Header("Required Trait (optional)")]
        public TraitData requiredTrait;
        
        [Tooltip("optional - direct mood hit")]
        [CanBeNull] public float moodImpact; 
    
        [Header("Cooldown")]
        public float cooldownSeconds = 60f;
    }

    [Serializable]
    public struct StatThreshold
    {
        public StatDataSO statDataSo;
        public ComparisonType comparison;
        public float value;
    }

    public enum ComparisonType { LessThan, GreaterThan }
}