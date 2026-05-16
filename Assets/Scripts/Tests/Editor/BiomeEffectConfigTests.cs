using System.Collections.Generic;
using Components.Blackboard.Stats;
using Components.Blackboard.Stats.Biome;
using MapGenerationSystem;
using NUnit.Framework;
using UnityEngine;

namespace Tests.Editor
{
    public class BiomeEffectConfigTests
    {
        private static StatDataSO CreateStatDef(string statName)
        {
            var def = ScriptableObject.CreateInstance<StatDataSO>();
            def.name = statName;
            def.defaultValue = 50f;
            def.minValue = 0;
            def.maxValue = 100;
            def.decreaseRate = 10f;
            return def;
        }

        private static BiomeEffectConfig CreateConfig(params BiomeStatModifier[] modifiers)
        {
            var config = ScriptableObject.CreateInstance<BiomeEffectConfig>();
            config.biomeModifiers = new List<BiomeStatModifier>(modifiers);
            return config;
        }

        private static BiomeStatModifier CreateModifier(EBiomeType biome, params StatDecayEntry[] entries)
        {
            return new BiomeStatModifier
            {
                biome = biome,
                statMultipliers = new List<StatDecayEntry>(entries)
            };
        }

        [Test]
        public void GetMultiplier_ReturnsCorrectValue_ForConfiguredBiomeAndStat()
        {
            var hungerDef = CreateStatDef("Hunger");
            var config = CreateConfig(
                CreateModifier(EBiomeType.Snow,
                    new StatDecayEntry { statData = hungerDef, decayMultiplier = 1.5f })
            );

            float multiplier = config.GetMultiplier(EBiomeType.Snow, "Hunger");

            Assert.AreEqual(1.5f, multiplier, 0.001f);
        }

        [Test]
        public void GetMultiplier_ReturnsOne_ForUnconfiguredBiome()
        {
            var hungerDef = CreateStatDef("Hunger");
            var config = CreateConfig(
                CreateModifier(EBiomeType.Snow,
                    new StatDecayEntry { statData = hungerDef, decayMultiplier = 1.5f })
            );

            float multiplier = config.GetMultiplier(EBiomeType.Plains, "Hunger");

            Assert.AreEqual(1f, multiplier, 0.001f);
        }

        [Test]
        public void GetMultiplier_ReturnsOne_ForUnconfiguredStat()
        {
            var hungerDef = CreateStatDef("Hunger");
            var config = CreateConfig(
                CreateModifier(EBiomeType.Snow,
                    new StatDecayEntry { statData = hungerDef, decayMultiplier = 1.5f })
            );

            float multiplier = config.GetMultiplier(EBiomeType.Snow, "Fatigue");

            Assert.AreEqual(1f, multiplier, 0.001f);
        }

        [Test]
        public void GetMultiplier_ReturnsOne_WhenNoModifiersDefined()
        {
            var config = CreateConfig();

            float multiplier = config.GetMultiplier(EBiomeType.Snow, "Hunger");

            Assert.AreEqual(1f, multiplier, 0.001f);
        }

        [Test]
        public void GetMultiplier_HandlesMultipleBiomes()
        {
            var hungerDef = CreateStatDef("Hunger");
            var config = CreateConfig(
                CreateModifier(EBiomeType.Snow,
                    new StatDecayEntry { statData = hungerDef, decayMultiplier = 1.5f }),
                CreateModifier(EBiomeType.Desert,
                    new StatDecayEntry { statData = hungerDef, decayMultiplier = 1.8f })
            );

            Assert.AreEqual(1.5f, config.GetMultiplier(EBiomeType.Snow, "Hunger"), 0.001f);
            Assert.AreEqual(1.8f, config.GetMultiplier(EBiomeType.Desert, "Hunger"), 0.001f);
        }

        [Test]
        public void GetMultiplier_HandlesMultipleStatsPerBiome()
        {
            var hungerDef = CreateStatDef("Hunger");
            var fatigueDef = CreateStatDef("Fatigue");
            var config = CreateConfig(
                CreateModifier(EBiomeType.Snow,
                    new StatDecayEntry { statData = hungerDef, decayMultiplier = 1.5f },
                    new StatDecayEntry { statData = fatigueDef, decayMultiplier = 1.3f })
            );

            Assert.AreEqual(1.5f, config.GetMultiplier(EBiomeType.Snow, "Hunger"), 0.001f);
            Assert.AreEqual(1.3f, config.GetMultiplier(EBiomeType.Snow, "Fatigue"), 0.001f);
        }

        [Test]
        public void GetMultiplier_ReturnsOne_ForWaterBiome_WhenNotConfigured()
        {
            var hungerDef = CreateStatDef("Hunger");
            var config = CreateConfig(
                CreateModifier(EBiomeType.Snow,
                    new StatDecayEntry { statData = hungerDef, decayMultiplier = 1.5f })
            );

            float multiplier = config.GetMultiplier(EBiomeType.Water, "Hunger");

            Assert.AreEqual(1f, multiplier, 0.001f);
        }

        [Test]
        public void GetMultiplier_ReturnsOne_ForOutOfBounds()
        {
            var hungerDef = CreateStatDef("Hunger");
            var config = CreateConfig(
                CreateModifier(EBiomeType.Snow,
                    new StatDecayEntry { statData = hungerDef, decayMultiplier = 1.5f })
            );

            float multiplier = config.GetMultiplier(EBiomeType.OutOfBounds, "Hunger");

            Assert.AreEqual(1f, multiplier, 0.001f);
        }

        [Test]
        public void GetMultiplier_NullStatData_ReturnsOne()
        {
            var config = CreateConfig(
                CreateModifier(EBiomeType.Snow,
                    new StatDecayEntry { statData = null, decayMultiplier = 2.0f })
            );

            float multiplier = config.GetMultiplier(EBiomeType.Snow, "Hunger");

            Assert.AreEqual(1f, multiplier, 0.001f);
        }

        [Test]
        public void GetMultiplier_CanReturnValuesBelow_One()
        {
            var hungerDef = CreateStatDef("Hunger");
            var config = CreateConfig(
                CreateModifier(EBiomeType.Forest,
                    new StatDecayEntry { statData = hungerDef, decayMultiplier = 0.7f })
            );

            float multiplier = config.GetMultiplier(EBiomeType.Forest, "Hunger");

            Assert.AreEqual(0.7f, multiplier, 0.001f,
                "Forest biome should allow reduced decay rate (multiplier below 1.0)");
        }
    }
}