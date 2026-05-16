using System;
using System.Collections.Generic;
using AI.Data;
using Components.Blackboard.Stats.Effects;
using UnityEngine;
using UnityEngine.Serialization;

namespace Components.Blackboard.Stats
{
    public class StatsComponent : BlackboardBase<StatInstance>
    {
        //stores a list of active status effects
        private readonly Dictionary<string, List<StatusEffectDataSO>> _activeEffects = new();

        // we store the most recent damage toward the villagers which will is most likely the cause of death
        //this is set when we apply status effects
        [HideInInspector]
        public string causeOfDeath;
        
        //Events
        public event Action<StatusEffectDataSO> OnEffectAdded;
        public event Action<StatusEffectDataSO> OnEffectRemoved;

        #region Lifecycle

        private void Start()
        {
            foreach (var statInstance in GetAllValues())
            {
                statInstance.Value.OnApplyEffect += ApplyEffect;

                statInstance.Value.OnRemoveEffect += RemoveEffect;
            }
        }

        private void FixedUpdate()
        {
            //update stats if they have a decrease rate
            foreach (var kvp in values)
            {
                var instance = kvp.Value;

                if (instance.Data is not StatDataSO statData || !(statData.decreaseRate > 0)) continue;

                if (instance.currentValue > instance.minValue) Modify(kvp.Key, -statData.decreaseRate * Time.deltaTime);
            }

            if (_activeEffects.Count <= 0) return;

            try
            {
                // Update and apply active effects values to stats
                foreach (var statEffectSO in _activeEffects.Values)
                foreach (var effect in statEffectSO)
                    effect.UpdateEffect(this, Time.deltaTime);
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
            }
        }

        #endregion
        
        public StatInstance Get(string key)
        {
            var instance = base.Get(key);

            return (StatInstance)instance ?? null;
        }

        public override Dictionary<string, StatInstance> GetAllValues()
        {
            return values;
        }

        public void ApplyEffect(StatusEffectDataSO effect)
        {
            //check if we already have the stat effect
            if (_activeEffects.ContainsKey(effect.name)) return;

            //init new list
            _activeEffects[effect.name] = new List<StatusEffectDataSO>
            {
                effect
            };
            
            //this status effect has a negative effect to the villagers health
            //remember it as it could be a potential cause of death
            foreach (var mod in effect.statModifications)
            {
                if (mod.targetStat.name == "Health" && mod.changePerSecond < 0)
                {
                    causeOfDeath = effect.name;
                }    
            }
            
            
            
            OnEffectAdded?.Invoke(effect);

            //this is used for timed effects that apply after actions
            effect.OnRemoveEffect += RemoveEffect;
        }

        private void RemoveEffect(StatusEffectDataSO effect)
        {
            OnEffectRemoved?.Invoke(effect);
            _activeEffects.Remove(effect.name);
        }

        public Dictionary<string, List<StatusEffectDataSO>> GetActiveEffects()
        {
            return _activeEffects;
        }
    }
}