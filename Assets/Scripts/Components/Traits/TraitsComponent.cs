using System.Collections.Generic;
using System.Linq;
using AI.Data;
using UnityEngine;
using Utilities;

namespace Components.Traits
{
    public struct ObservationReaction
    {
        public float multiplier;
        public float bonus;
        public bool hadAnyReactions;
    }

    namespace Components.Traits
    {
        public class TraitsComponent : MonoBehaviour
        {
            /// <summary>
            /// Defines what traits can be added and how many
            /// </summary>
            [SerializeField] private TraitConfiguration traitConfiguration;
            
            /// <summary>
            /// These are traits that can be added and removed at any point
            /// these can be temporary via other villagers or due to events
            /// </summary>
            private readonly List<TraitData> acquiredTraits = new();
            private readonly Dictionary<StringKey, int> actionCounters = new();

            /// These are traits that CANNOT be removed, usually added at the start of the game 
            /// Or when a villager is created
            private readonly List<TraitData> permanentTraits = new();
            
            // Stores a list of all traits
            private readonly HashSet<StringKey> traitCache = new();

            private void Start()
            {
                if (traitConfiguration == null)
                {
                    Debug.LogError("No Trait Configuration found!");
                    return;
                }

                InitialisePermanentTraits();
            }

            /// <summary>
            /// Get random traits based on config when the village has spawned
            /// these will be their starting traits
            /// </summary>
            private void InitialisePermanentTraits()
            {
                var availableTraits = new List<TraitData>(traitConfiguration.traitDataList);

                //shuffle the traits
                MathUtil.Shuffle(availableTraits);

                var traitsAdded = 0;

                foreach (var trait in availableTraits.Where(trait =>
                             Random.value <= traitConfiguration.chanceToAddTrait))
                {
                    AddPermanentTrait(trait);
                    traitsAdded++;

                    if (traitConfiguration.maxTraits > 0 && traitsAdded >= traitConfiguration.maxTraits)
                        break;
                }
            }

            /// <summary>
            /// Adds a permenent trait to the the list
            /// </summary>
            /// <param name="trait"></param>
            private void AddPermanentTrait(TraitData trait)
            {
                permanentTraits.Add(trait);
                traitCache.Add(trait.traitKey);
            }

            /// <summary>
            /// Checks if we can add an acquired trait
            /// </summary>
            /// <param name="actionKey"></param>
            private void CheckTraitAcquisition(StringKey actionKey)
            {
                foreach (var trait in traitConfiguration.traitDataList)
                {
                    if (traitCache.Contains(trait.traitKey)) continue;
                    if (trait.achieveTraitThreshold <= 0) continue;

                    if (actionCounters[actionKey] >= trait.achieveTraitThreshold) AddAcquiredTrait(trait);
                }
            }
            
            public void AddAcquiredTrait(TraitData trait)
            {
                if (traitCache.Contains(trait.traitKey)) return;

                acquiredTraits.Add(trait);
                traitCache.Add(trait.traitKey);
            }

            public void IncrementActionCounter(StringKey actionKey)
            {
                if (!actionCounters.ContainsKey(actionKey))
                    actionCounters[actionKey] = 0;

                actionCounters[actionKey]++;
                CheckTraitAcquisition(actionKey);
            }

            public float GetConsiderationBias(StringKey considerationKey)
            {
                var total = 0f;

                foreach (var trait in permanentTraits.Concat(acquiredTraits))
                    if (trait.considerationBias.TryGetValue(considerationKey, out var bias))
                        total += bias;

                return total;
            }

            public ObservationReaction GetObservationReaction(EObservationContext context)
            {
                float totalMultiplier = 1f;
                float totalBonus = 0f;
                int traitCount = 0;

                foreach (var trait in permanentTraits.Concat(acquiredTraits))
                {
                    if (trait.TryGetObservationBias(context, out var bias))
                    {
                        totalMultiplier *= bias.opinionMultiplier;
                        totalBonus += bias.opinionBonus;
                        traitCount++;
                    }
                }

                return new ObservationReaction
                {
                    multiplier = totalMultiplier,
                    bonus = totalBonus,
                    hadAnyReactions = traitCount > 0
                };
            }

            public bool HasTrait(StringKey traitKey)
            {
                return traitCache.Contains(traitKey);
            }

            public IEnumerable<TraitData> GetAllTraits()
            {
                return permanentTraits.Concat(acquiredTraits);
            }

            public IEnumerable<StringKey> GetAllTraitsKeys()
            {
                return permanentTraits.Select(x => x.traitKey).Where(x => x is not null);
            }

            public float GetActionBias(string actionName)
            {
                float total = 0f;
                foreach (var trait in permanentTraits.Concat(acquiredTraits))
                foreach (var ab in trait.actionBiases)
                    if (ab.actionKey != null && ab.actionKey.name == actionName)
                        total += ab.bias;
                return total;
            }
        }
    }
}