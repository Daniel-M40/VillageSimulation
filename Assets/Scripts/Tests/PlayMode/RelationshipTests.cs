using System.Collections;
using Components.Relationship;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Tests.PlayMode
{
    /// <summary>
    /// Play Mode tests for MonoBehaviour-dependent systems.
    /// These require Unity's update loop and scene context.
    /// </summary>
    public class RelationshipTests
    {
        private GameObject _ownerGO;
        private RelationshipComponent _relationship;

        [SetUp]
        public void SetUp()
        {
            _ownerGO = new GameObject("TestOwner");
            _relationship = _ownerGO.AddComponent<RelationshipComponent>();
            _relationship.SetOwner("TestOwner");
        }

        [TearDown]
        public void TearDown()
        {
            Object.Destroy(_ownerGO);
        }

        [Test]
        public void TryAdd_NewRelationship_ReturnsTrue()
        {
            var result = _relationship.TryAdd("AgentB", null);

            Assert.IsTrue(result, "First add of a new agent should return true");
            Assert.IsTrue(_relationship.HasRelationship("AgentB"));
        }

        [Test]
        public void TryAdd_DuplicateRelationship_ReturnsFalse()
        {
            _relationship.TryAdd("AgentB", null);
            var result = _relationship.TryAdd("AgentB", null);

            Assert.IsFalse(result, "Adding same agent twice should return false");
        }

        [Test]
        public void TryAdd_SelfReference_ReturnsFalse()
        {
            var result = _relationship.TryAdd("TestOwner", null);

            Assert.IsFalse(result, "Should not add a relationship with self");
        }

        [Test]
        public void GetOpinion_UnknownAgent_ReturnsZero()
        {
            var opinion = _relationship.GetOpinion("UnknownAgent");

            Assert.AreEqual(0f, opinion, 0.001f, "Unknown agent should have neutral opinion");
        }

        [Test]
        public void ModifyOpinion_ClampsToMaxRange()
        {
            _relationship.TryAdd("AgentB", null);

            // Push opinion well above max (default 100)
            _relationship.ModifyOpinion("AgentB", 200f);

            Assert.AreEqual(100f, _relationship.GetOpinion("AgentB"), 0.001f,
                "Opinion should be clamped to maxOpinion");
        }

        [Test]
        public void ModifyOpinion_ClampsToMinRange()
        {
            _relationship.TryAdd("AgentB", null);

            _relationship.ModifyOpinion("AgentB", -200f);

            Assert.AreEqual(-100f, _relationship.GetOpinion("AgentB"), 0.001f,
                "Opinion should be clamped to -maxOpinion");
        }

        [Test]
        public void ModifyOpinion_AccumulatesCorrectly()
        {
            _relationship.TryAdd("AgentB", null);

            _relationship.ModifyOpinion("AgentB", 30f);
            _relationship.ModifyOpinion("AgentB", -10f);

            Assert.AreEqual(20f, _relationship.GetOpinion("AgentB"), 0.001f);
        }

        [Test]
        public void ModifyFamiliarity_IncreasesValue()
        {
            _relationship.TryAdd("AgentB", null);

            _relationship.ModifyFamiliarity("AgentB", 25f);

            Assert.AreEqual(25f, _relationship.GetFamiliarity("AgentB"), 0.001f);
        }

        [Test]
        public void GetAllRelationships_ReturnsAllAdded()
        {
            _relationship.TryAdd("AgentB", null);
            _relationship.TryAdd("AgentC", null);
            _relationship.TryAdd("AgentD", null);

            var all = _relationship.GetAllRelationships();

            Assert.AreEqual(3, all.Count);
            Assert.IsTrue(all.ContainsKey("AgentB"));
            Assert.IsTrue(all.ContainsKey("AgentC"));
            Assert.IsTrue(all.ContainsKey("AgentD"));
        }

        [Test]
        public void AddMemoryTag_StoresTagOnRelationship()
        {
            _relationship.TryAdd("AgentB", null);

            _relationship.AddMemoryTag("AgentB", "witnessed_stealing");

            var data = _relationship.GetRelationship("AgentB");
            Assert.IsNotNull(data);
            Assert.Contains("witnessed_stealing", data.memoryTags);
        }

        [Test]
        public void OnOpinionChanged_FiresWhenOpinionModified()
        {
            _relationship.TryAdd("AgentB", null);

            string firedAgent = null;
            float firedValue = 0f;
            _relationship.OnOpinionChanged += (agent, val) =>
            {
                firedAgent = agent;
                firedValue = val;
            };

            _relationship.ModifyOpinion("AgentB", 15f);

            Assert.AreEqual("AgentB", firedAgent);
            Assert.AreEqual(15f, firedValue, 0.001f);
        }
    }
}