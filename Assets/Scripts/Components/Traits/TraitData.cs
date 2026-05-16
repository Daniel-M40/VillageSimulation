using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using AI.Data;
using JetBrains.Annotations;
using UnityEngine;

namespace Components.Traits
{
    public enum EObservationContext
    {
        CompliantWork,      // Doing expected work during work hours
        SlackingWork,       // Not working during work hours
        SurvivalBehavior,   // Handling survival needs
        LeisureBehavior,    // Engaging in leisure
        SocialBehavior,     // Socializing
        RestBehavior,       // Resting
        Stealing            // Caught stealing resources
    }

    
    [Serializable]
    public struct ConsiderationBiasPair
    {
        public StringKey considerationKey;

        [Range(-1, 1)] public float bias;
    }
    
    [Serializable]
    public struct ObservationReactionBias
    {
        [Tooltip("The category of behavior being observed")]
        public EObservationContext context;

        [Tooltip("Multiplier applied to opinion delta (1.0 = neutral, >1 = amplify, <1 = dampen)")]
        [Range(0f, 3f)]
        public float opinionMultiplier;

        [Tooltip("Optional flat bonus/penalty added after multiplier")]
        [Range(-20f, 20f)]
        public float opinionBonus;
    }
    
    [Serializable]
    public struct ActionBiasPair
    {
        public StringKey actionKey;
        [Range(-1, 1)] public float bias;
    }

    [CreateAssetMenu(menuName = "AI/Trait/TraitData")]
    public class TraitData : ScriptableObject
    {
        public StringKey traitKey;

        [Header("Consideration Preferences")]
        [SerializeField] public List<ConsiderationBiasPair> considerationBiases = new();

        [Header("Action Preferences")]
        [SerializeField] public List<ActionBiasPair> actionBiases = new();

        
        [Header("Observation Reactions")]
        [Tooltip("How this trait affects reactions when observing others")]
        [SerializeField] public List<ObservationReactionBias> observationBiases = new();

        [Tooltip("How many times you need to complete an action to gain this trait")]
        public int achieveTraitThreshold;

        [Tooltip("What action they need to complete to achieve this trait")] [CanBeNull]
        public StringKey actionEffectKey;

        private Dictionary<StringKey, float> _biasCache;
        private Dictionary<EObservationContext, ObservationReactionBias> _observationBiasCache;
        
        
        public Dictionary<StringKey, float> considerationBias
        {
            get
            {
                if (_biasCache == null)
                    _biasCache = considerationBiases
                        .GroupBy(x => x.considerationKey)
                        .ToDictionary(g => g.Key, g => g.Sum(x => x.bias));
                return _biasCache;
            }
        }

        public bool TryGetObservationBias(EObservationContext context, out ObservationReactionBias bias)
        {
            if (_observationBiasCache == null)
            {
                // Use GroupBy to handle duplicate contexts gracefully (last one wins)
                _observationBiasCache = observationBiases
                    .GroupBy(x => x.context)
                    .ToDictionary(g => g.Key, g => g.Last());
            }

            return _observationBiasCache.TryGetValue(context, out bias);
        }
    }
}