using System;
using System.Collections.Generic;
using MapGenerationSystem;
using UnityEngine;

namespace Components.Blackboard.Stats.Biome
{
    [CreateAssetMenu(menuName = "UtilityAI/Biome Effect Config")]
    public class BiomeEffectConfig : ScriptableObject
    {
        [Tooltip("Per-biome modifiers applied to stat decay rates.")]
        public List<BiomeStatModifier> biomeModifiers = new();

        /// <summary>
        /// Returns the decay rate multiplier for a given biome and stat.
        /// Falls back to 1.0 if no modifier is defined.
        /// </summary>
        public float GetMultiplier(EBiomeType biome, string statName)
        {
            foreach (var modifier in biomeModifiers)
            {
                if (modifier.biome != biome) continue;

                foreach (var entry in modifier.statMultipliers)
                {
                    if (entry.statData != null && entry.statData.name == statName)
                        return entry.decayMultiplier;
                }
            }

            return 1f;
        }
    }

    [Serializable]
    public class BiomeStatModifier
    {
        public EBiomeType biome;
        public List<StatDecayEntry> statMultipliers = new();
    }

    [Serializable]
    public class StatDecayEntry
    {
        public StatDataSO statData;

        [Tooltip("Multiplier applied to this stat's base decay rate in this biome. 1.0 = no change, 1.5 = 50% faster decay.")]
        [Range(0.5f, 3.0f)]
        public float decayMultiplier = 1f;
    }
}