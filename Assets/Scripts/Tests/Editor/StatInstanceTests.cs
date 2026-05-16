using Components.Blackboard.Stats;
using Components.Blackboard.Stats.Effects;
using NUnit.Framework;
using UnityEngine;

namespace Tests.Editor
{
    public class StatInstanceTests
    {
        private static StatusEffectDataSO CreateStatusEffect(string effectName)
        {
            var effect = ScriptableObject.CreateInstance<StatusEffectDataSO>();
            effect.name = effectName;
            return effect;
        }

        private static StatDataSO CreateStatDef(string defName, float defaultVal, int min, int max,
            StatEffectTrigger[] triggers = null)
        {
            var def = ScriptableObject.CreateInstance<StatDataSO>();
            def.name = defName;
            def.defaultValue = defaultVal;
            def.minValue = min;
            def.maxValue = max;
            def.decreaseRate = 0f;
            def.statTriggers = triggers;
            return def;
        }

        [Test]
        public void ThresholdCrossDown_FiresApplyEffect()
        {
            var starvingEffect = CreateStatusEffect("Starving");
            var triggers = new[]
            {
                new StatEffectTrigger
                {
                    thresholdValue = 20f,
                    effect = starvingEffect,
                    type = EffectTriggerType.ApplyBelow_RemoveAbove
                }
            };

            var def = CreateStatDef("Hunger", 50f, 0, 100, triggers);
            var stat = new StatInstance(def);
            stat.SetValue(50f);

            StatusEffectDataSO appliedEffect = null;
            stat.OnApplyEffect += effect => appliedEffect = effect;

            stat.SetValue(15f);

            Assert.IsNotNull(appliedEffect, "Should fire OnApplyEffect when crossing below threshold");
            Assert.AreEqual("Starving", appliedEffect.name);
        }

        [Test]
        public void ThresholdCrossUp_FiresRemoveEffect()
        {
            var starvingEffect = CreateStatusEffect("Starving");
            var triggers = new[]
            {
                new StatEffectTrigger
                {
                    thresholdValue = 20f,
                    effect = starvingEffect,
                    type = EffectTriggerType.ApplyBelow_RemoveAbove
                }
            };

            var def = CreateStatDef("Hunger", 10f, 0, 100, triggers);
            var stat = new StatInstance(def);
            stat.SetValue(10f);

            StatusEffectDataSO removedEffect = null;
            stat.OnRemoveEffect += effect => removedEffect = effect;

            stat.SetValue(50f);

            Assert.IsNotNull(removedEffect, "Should fire OnRemoveEffect when crossing above threshold");
            Assert.AreEqual("Starving", removedEffect.name);
        }

        [Test]
        public void NoThresholdCross_DoesNotFireEvent()
        {
            var effect = CreateStatusEffect("WellFed");
            var triggers = new[]
            {
                new StatEffectTrigger
                {
                    thresholdValue = 80f,
                    effect = effect,
                    type = EffectTriggerType.ApplyAbove_RemoveBelow
                }
            };

            var def = CreateStatDef("Hunger", 50f, 0, 100, triggers);
            var stat = new StatInstance(def);
            stat.SetValue(50f);

            bool eventFired = false;
            stat.OnApplyEffect += _ => eventFired = true;
            stat.OnRemoveEffect += _ => eventFired = true;

            stat.SetValue(60f);

            Assert.IsFalse(eventFired, "Should not fire events when threshold is not crossed");
        }

        [Test]
        public void ApplyAbove_FiresWhenCrossingUp()
        {
            var wellFedEffect = CreateStatusEffect("WellFed");
            var triggers = new[]
            {
                new StatEffectTrigger
                {
                    thresholdValue = 80f,
                    effect = wellFedEffect,
                    type = EffectTriggerType.ApplyAbove_RemoveBelow
                }
            };

            var def = CreateStatDef("Hunger", 50f, 0, 100, triggers);
            var stat = new StatInstance(def);
            stat.SetValue(50f);

            StatusEffectDataSO appliedEffect = null;
            stat.OnApplyEffect += e => appliedEffect = e;

            stat.SetValue(90f);

            Assert.IsNotNull(appliedEffect, "ApplyAbove should fire when crossing above threshold");
        }

        [Test]
        public void Increase_TriggersThresholdCheck()
        {
            var effect = CreateStatusEffect("WellFed");
            var triggers = new[]
            {
                new StatEffectTrigger
                {
                    thresholdValue = 80f,
                    effect = effect,
                    type = EffectTriggerType.ApplyAbove_RemoveBelow
                }
            };

            var def = CreateStatDef("Hunger", 70f, 0, 100, triggers);
            var stat = new StatInstance(def);
            stat.SetValue(70f);

            StatusEffectDataSO appliedEffect = null;
            stat.OnApplyEffect += e => appliedEffect = e;

            stat.Increase(20f);

            Assert.IsNotNull(appliedEffect, "Increase should trigger threshold check");
        }

        [Test]
        public void Decrease_TriggersThresholdCheck()
        {
            var effect = CreateStatusEffect("Starving");
            var triggers = new[]
            {
                new StatEffectTrigger
                {
                    thresholdValue = 20f,
                    effect = effect,
                    type = EffectTriggerType.ApplyBelow_RemoveAbove
                }
            };

            var def = CreateStatDef("Hunger", 50f, 0, 100, triggers);
            var stat = new StatInstance(def);
            stat.SetValue(50f);

            StatusEffectDataSO appliedEffect = null;
            stat.OnApplyEffect += e => appliedEffect = e;

            stat.Decrease(35f);

            Assert.IsNotNull(appliedEffect, "Decrease should trigger threshold check");
        }
    }
}