using System.Collections.Generic;
using AI.Data;
using Components.Traits;
using NUnit.Framework;
using UnityEngine;

namespace Tests.Editor
{
    public class TraitDataTests
    {
        private static StringKey CreateKey(string keyName)
        {
            var key = ScriptableObject.CreateInstance<StringKey>();
            key.name = keyName;
            return key;
        }

        [Test]
        public void ConsiderationBias_ReturnsCachedValues()
        {
            var hungerKey = CreateKey("Hunger");
            var fatigueKey = CreateKey("Fatigue");

            var traitData = ScriptableObject.CreateInstance<TraitData>();
            traitData.considerationBiases = new List<ConsiderationBiasPair>
            {
                new ConsiderationBiasPair { considerationKey = hungerKey, bias = 0.2f },
                new ConsiderationBiasPair { considerationKey = fatigueKey, bias = -0.15f }
            };

            var biases = traitData.considerationBias;

            Assert.IsTrue(biases.ContainsKey(hungerKey));
            Assert.AreEqual(0.2f, biases[hungerKey], 0.001f);
            Assert.AreEqual(-0.15f, biases[fatigueKey], 0.001f);
        }

        [Test]
        public void ObservationBias_ReturnsCorrectContext()
        {
            var traitData = ScriptableObject.CreateInstance<TraitData>();
            traitData.observationBiases = new List<ObservationReactionBias>
            {
                new ObservationReactionBias
                {
                    context = EObservationContext.SlackingWork,
                    opinionMultiplier = 1.5f,
                    opinionBonus = -5f
                },
                new ObservationReactionBias
                {
                    context = EObservationContext.CompliantWork,
                    opinionMultiplier = 1.0f,
                    opinionBonus = 3f
                }
            };

            Assert.IsTrue(traitData.TryGetObservationBias(EObservationContext.SlackingWork, out var slackBias));
            Assert.AreEqual(1.5f, slackBias.opinionMultiplier, 0.001f);
            Assert.AreEqual(-5f, slackBias.opinionBonus, 0.001f);

            Assert.IsTrue(traitData.TryGetObservationBias(EObservationContext.CompliantWork, out var workBias));
            Assert.AreEqual(3f, workBias.opinionBonus, 0.001f);

            Assert.IsFalse(traitData.TryGetObservationBias(EObservationContext.LeisureBehavior, out _),
                "Should return false for unconfigured context");
        }

        [Test]
        public void EmptyBiases_ReturnsEmptyDictionary()
        {
            var traitData = ScriptableObject.CreateInstance<TraitData>();
            traitData.considerationBiases = new List<ConsiderationBiasPair>();

            Assert.AreEqual(0, traitData.considerationBias.Count);
        }
    }
}