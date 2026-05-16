using System;
using System.Collections.Generic;
using AI.Strategies.Location;
using Components.Blackboard;
using Components.Blackboard.Stats.Effects;
using Components.Relationship;
using Components.Traits;
using Enum;
using JetBrains.Annotations;
using UnityEngine;

namespace AI.Data
{
    [Serializable]
    [CreateAssetMenu(menuName = "GOAP/Agent Action")]
    public class AgentActionData : ScriptableObject
    {
        [Header("Action Info")] public string actionName;

        [Range(0.1f, 10f)] public float priority = 1f;

        [Tooltip("Determines whether the agent with produce thoughts with this action")]
        public bool producesThoughts;

        [Header("Smart Object Requirement")]
        [Tooltip("Type of smart object this action requires (e.g., 'Tree', 'Table'). Leave empty if no object needed.")]
        [CanBeNull]
        public StringKey requiredObjectType;
        
        public bool requiresReservation;

        [Header("Strategy Configuration")] public EStrategyType strategyType;

        [Header("Relationship Configuration")] public RelationshipEffectTrigger relationshipEffectTrigger; 
        
        [CanBeNull] public StatEffectTrigger[] completionEffects;

        [Header("Location Strategy")] public LocationStrategy locationStrategy;

        [Header("Spawn Object")] [Tooltip("Prefab that will be spawned when entity performs action")] [CanBeNull]
        public GameObject spawnObject;

        [Tooltip("Duration for Idle/Consume strategies")]
        public float duration = 5f;

        [Tooltip("Wander radius for Wander strategy")]
        public float wanderRadius = 10f;

        [Header("Consume Strategy Settings")] public BlackboardDataSO blackboardDataSO;

        [Tooltip("How often to increase/decrease the value")]
        public float incrementTimer = 1f;

        public float increase;
        public float decrease;

        [Header("GOAP Relationships")] [Tooltip("Beliefs that must be true before this action can execute")]
        public List<StringKey> preconditionKeys = new();

        [Tooltip("Beliefs that become true after this action completes")]
        public List<StringKey> effectKeys = new();

        [Header("Editor Visualization")] [TextArea(3, 5)]
        public string description;
    }
}