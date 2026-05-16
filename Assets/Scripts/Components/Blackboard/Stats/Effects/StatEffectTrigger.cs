using System;
using UnityEngine;

namespace Components.Blackboard.Stats.Effects
{
    public enum EffectTriggerType
    {
        ApplyBelow_RemoveAbove, //apply this effect below a certain value and remove above
        ApplyAbove_RemoveBelow, //apply this effect above a certain value and remove below
        Timed //timed stat effect that will run out.
    }

    [Serializable]
    public struct StatEffectTrigger
    {
        [Tooltip("the value which dictates when the apply the affect, only used for apply below/above and vise versa")]
        public float thresholdValue;

        [Tooltip("which stat to effect")] public StatusEffectDataSO effect;

        [Tooltip("how this stat effect should be applied")]
        public EffectTriggerType type;

        [Tooltip("how long it lasts, only applied to Timed trigger types")]
        public float duration;
    }
}