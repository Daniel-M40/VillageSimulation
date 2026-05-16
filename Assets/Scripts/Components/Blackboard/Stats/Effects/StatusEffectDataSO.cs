using System;
using System.Linq;
using AI.Data;
using UnityEngine;

namespace Components.Blackboard.Stats.Effects
{
    [CreateAssetMenu(menuName = "Effects/StatusEffect")]
    public class StatusEffectDataSO : ScriptableObject
    {
        public StatModification[] statModifications;
        [SerializeField] public StringKey key;
        private CountdownTimer _logTimer;

        //this is primarily for UI purposes
        private float duration;

        //tell the stat component to remove this effect
        public event Action<StatusEffectDataSO> OnRemoveEffect;

        public virtual void UpdateEffect(StatsComponent statsComponent, float deltaTime)
        {
            // if the effect its self is a timed effect, decrease time
            if (_logTimer != null) _logTimer.Tick(deltaTime);

            //update the target stat
            foreach (var mod in statModifications)
            {
                statsComponent.Modify(mod.targetStat.name, mod.changePerSecond * deltaTime);
            }
        }

        public void SetDuration(float duration)
        {
            this.duration = duration;
            _logTimer = new CountdownTimer(duration);
            _logTimer.Start();

            _logTimer.OnTimerStop += () => { OnRemoveEffect?.Invoke(this); };
        }

        public float GetTotalRateChange()
        {
            return statModifications.Sum(mods => mods.changePerSecond);
        }

        public float GetDuration()
        {
            return duration;
        }

        [Serializable]
        public struct StatModification
        {
            public StatDataSO targetStat;
            public float changePerSecond;
        }
    }
}