using System;
using Components.Blackboard.Stats.Effects;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Components.Blackboard.Stats
{
    [Serializable]
    public class StatInstance : BlackboardInstance
    {
        public float decreaseRate;
        private StatDataSO _dataSo;
        private float _previousValue;
        
        //stat instances have their own effects they can apply
        //e.g hunger has thresholds to say if its well fed, starving
        public event Action<StatusEffectDataSO> OnApplyEffect;
        public event Action<StatusEffectDataSO> OnRemoveEffect;

        public StatInstance(StatDataSO a, StatDataSO b) : base(a)
        {
            _previousValue = currentValue;
        }

        public StatInstance(StatDataSO def) : base(def)
        {
            _dataSo = def;
            decreaseRate = def.decreaseRate;

            //random value on stats so each village does something different
            currentValue = Math.Clamp(def.defaultValue + Random.Range(-20, 20), minValue, maxValue);
            ;

            _previousValue = currentValue;
        }



        public override void Increase(float amount)
        {
            _previousValue = currentValue;
            base.Increase(amount);
            CheckThresholds();
        }

        public override void Decrease(float amount)
        {
            _previousValue = currentValue;
            base.Decrease(amount);
            CheckThresholds();
        }

        public override void SetValue(float value)
        {
            base.SetValue(value);
            CheckThresholds();
        }

        public float GetDecreaseRate()
        {
            return decreaseRate;
        }

        private void ThresholdCheck(StatEffectTrigger trigger)
        {
            var crossedDown = _previousValue > trigger.thresholdValue && currentValue <= trigger.thresholdValue;
            var crossedUp = _previousValue <= trigger.thresholdValue && currentValue > trigger.thresholdValue;

            switch (trigger.type)
            {
                case EffectTriggerType.ApplyBelow_RemoveAbove:
                {
                    if (crossedDown)
                        OnApplyEffect?.Invoke(trigger.effect);

                    if (crossedUp)
                        OnRemoveEffect?.Invoke(trigger.effect);

                    break;
                }

                case EffectTriggerType.ApplyAbove_RemoveBelow:
                {
                    if (crossedUp)
                        OnApplyEffect?.Invoke(trigger.effect);

                    if (crossedDown)
                        OnRemoveEffect?.Invoke(trigger.effect);

                    break;
                }

                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private void CheckThresholds()
        {
            if (Data is not StatDataSO statData) return;

            //if no threshold has been set then no need to do the below
            if (statData?.statTriggers == null || statData.statTriggers?.Length <= 0) return;

            foreach (var threshold in statData?.statTriggers)
            {
                if (threshold.effect is null)
                {
                    Debug.LogError($"Effect Threshold on Stat {statData.name} has null effects");
                    continue;
                }

                if (threshold.type != EffectTriggerType.Timed) ThresholdCheck(threshold);
            }
        }

        public bool ShowInUI()
        {
            return _dataSo.displayInUI;
        }

        public bool CausesDeathWhenEmpty()
        {
            return _dataSo.causesDeathWhenDepleted;
        }
    }
}