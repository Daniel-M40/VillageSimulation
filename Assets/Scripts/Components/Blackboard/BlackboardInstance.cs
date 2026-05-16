using System;
using UnityEngine;

namespace Components.Blackboard
{
    [Serializable]
    public class BlackboardInstance
    {
        public float currentValue;
        public int minValue;
        public int maxValue = 100;
        internal BlackboardDataSO Data;

        public BlackboardInstance(BlackboardDataSO def)
        {
            Data = def;
            currentValue = def.defaultValue;
            minValue = def.minValue;
            maxValue = def.maxValue;
        }

        public BlackboardInstance(BlackboardDataSO def, BlackboardDataSO def2)
        {
            Data = def;
            currentValue = def.defaultValue;
            minValue = def.minValue;
            maxValue = def.maxValue;
        }

        public float GetCurrentValue()
        {
            return currentValue;
        }

        public float GetCurrentValueNormalised()
        {
            return Mathf.Clamp01((currentValue - minValue) / (maxValue - minValue));
        }

        public string GetName()
        {
            return Data.name;
        }

        public bool DebugLog()
        {
            return Data.debugLog;
        }

        public virtual void SetValue(float value)
        {
            currentValue = Mathf.Clamp(value, minValue, maxValue);
        }

        /// <summary>
        ///     Increase a value by the specified amount.
        /// </summary>
        public virtual void Increase(float amount)
        {
            amount = currentValue + amount;
            SetValue(amount);
        }

        /// <summary>
        ///     Decrease a value by the specified amount.
        /// </summary>
        public virtual void Decrease(float amount)
        {
            amount = currentValue - amount;
            SetValue(amount);
        }
    }
}