using System;
using Components.Blackboard.Stats.Effects;
using JetBrains.Annotations;
using UnityEngine;

namespace Components.Blackboard.Stats
{
    [Serializable]
    [CreateAssetMenu(menuName = "UtilityAI/StatData")]
    public class StatDataSO : BlackboardDataSO
    {
        public bool displayInUI = true;

        [Tooltip("Rate at which this stat decreases per second. Set to 0 for no decay.")]
        public float decreaseRate = 10f;

        [CanBeNull] public StatEffectTrigger[] statTriggers;

        public bool causesDeathWhenDepleted;
    }
}