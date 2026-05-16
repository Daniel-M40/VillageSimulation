using System;
using UnityEngine;

namespace Event.Effects
{
    [CreateAssetMenu(menuName = "Events/World Event Effect")]
    public class WorldEventEffect : ScriptableObject
    {
        [Tooltip("Must match an EventTemplate.templateId")]
        public string templateId;

        [Tooltip("How long this effect persists (seconds). 0 = instant only.")]
        public float durationSeconds = 300f;

        [Header("Instant Resource Changes")]
        [Tooltip("One-shot modifications to village blackboard values")]
        public ResourceMod[] instantResourceChanges;

        [Header("Periodic Drain")]
        [Tooltip("Ongoing drain applied every tick during the effect duration")]
        public DrainEffect[] periodicDrains;

        [Header("Hunting Yield Modifier")]
        [Tooltip("Multiplier on hunting food reward (1.0 = no change, 0.3 = 30% yield)")]
        [Range(0f, 3f)]
        public float huntingRewardMultiplier = 1f;
    }

    [Serializable]
    public struct ResourceMod
    {
        [Tooltip("Blackboard key to modify (e.g. FoodResource)")]
        public string blackboardKey;

        [Tooltip("Amount to add (positive) or subtract (negative)")]
        public float delta;
    }

    [Serializable]
    public struct DrainEffect
    {
        public enum DrainTarget { VillageResource, VillagerStat }

        public DrainTarget target;

        [Tooltip("Blackboard/stat key to drain (e.g. FoodResource or Fatigue)")]
        public string key;

        [Tooltip("Amount removed per tick (positive value = drain)")]
        public float amountPerTick;

        [Tooltip("Seconds between each tick")]
        public float tickInterval;
    }
}
