using System;
using System.Collections.Generic;
using AI;
using Components.Blackboard.Stats.StatCondition;
using Components.Traits.Components.Traits;
using UnityEngine;

namespace Components.Blackboard.Stats
{
    public class StatConditionEvaluator : MonoBehaviour
    {
        [SerializeField] private List<StatConditionTrigger> triggers = new();
    
        [SerializeField] private float evaluationInterval = 5f;
        private CountdownTimer _evalTimer;
        
        private StatsComponent _stats;
        private TraitsComponent _traits;
        private Dictionary<string, float> _lastTriggered = new();
    
        private void Start()
        {
            _stats = GetComponent<StatsComponent>();
            _traits = GetComponent<TraitsComponent>();
    
            _evalTimer = new CountdownTimer(evaluationInterval);
            _evalTimer.OnTimerStop += () =>
            {
                Evaluate();
                _evalTimer.Start();
            };
            _evalTimer.Start();
        }

        private void FixedUpdate()
        {
            _evalTimer.Tick(Time.deltaTime);
        }

        public void Evaluate()
        {
            foreach (var trigger in triggers)
            {
                if (_lastTriggered.TryGetValue(trigger.triggerName, out var last) 
                    && Time.time - last < trigger.cooldownSeconds) continue;
            
                if (!AllConditionsMet(trigger)) continue;
            
                // Grant trait
                if (trigger.traitToGrant != null)
                    _traits?.AddAcquiredTrait(trigger.traitToGrant);
            
                _lastTriggered[trigger.triggerName] = Time.time;
            }
        }
    
        private bool AllConditionsMet(StatConditionTrigger trigger)
        {
            foreach (var cond in trigger.conditions)
            {
                var stat = _stats.Get(cond.statDataSo.name);
                if (stat == null) return false;
                
                if (trigger.requiredTrait != null && 
                    (_traits == null || !_traits.HasTrait(trigger.requiredTrait.traitKey)))
                    return false;
                
                bool met = cond.comparison == ComparisonType.LessThan 
                    ? stat.currentValue < cond.value 
                    : stat.currentValue > cond.value;
            
                if (!met) return false;
            }
            return true;
        }
    }
}