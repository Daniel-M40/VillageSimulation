using System;
using System.Collections.Generic;
using AI;
using UnityEngine;

namespace Components.Relationship
{
    [Serializable]
    public class RelationshipData
    {
        public float opinion = 0f;            // -100 to 100 (start neutral)
        public float familiarity = 0f;        // 0 to 100 (strangers at first)
        public float lastInteractionTime = Time.time;
        public float totalTimeNearby;
        public List<string> memoryTags = new();

    }

    public class RelationshipComponent : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private float opinionDecayRate = 0.5f;      // per minute, drift toward 0
        [SerializeField] private float familiarityGainRate = 1f;     // per second while nearby
        [SerializeField] private float maxOpinion = 100f;
        [SerializeField] private float maxFamiliarity = 100f;

        //Keeps track of current entity relationships using instance id and any data associated with that
        private readonly Dictionary<string, RelationshipData> _currentRelationships = new();

        private string ownerName { get; set; }
        public event Action<string, float> OnOpinionChanged;
        public event Action<string, float> OnFamiliarityChanged;
        public event Action<string> OnNewRelationship;

        private void Update()
        {
            // Opinion decay — strong feelings fade over time
            // This prevents permanent grudges from a single observation
            foreach (var kvp in _currentRelationships)
            {
                var data = kvp.Value;
                if (Mathf.Abs(data.opinion) < 0.1f) continue;

                var decay = opinionDecayRate * Time.deltaTime / 60f;
                data.opinion = Mathf.MoveTowards(data.opinion, 0f, decay);
            }
        }
        
        public void SetOwner(string ownerName) => this.ownerName = ownerName;

        /// <summary>
        /// Add a new relationship if one doesn't exist yet.
        /// Returns true if this is a first meeting.
        /// </summary>
        public bool TryAdd(string agentEntityName, GoapAgent agent)
        {
            //dont add the owner
            if (agentEntityName == ownerName) return false;
            
            if (_currentRelationships.ContainsKey(agentEntityName)) return false;

            _currentRelationships[agentEntityName] = new RelationshipData();
            OnNewRelationship?.Invoke(agentEntityName);
            return true;
        }

        public float GetOpinion(string agentEntityName)
        {
            return _currentRelationships.TryGetValue(agentEntityName, out var data) ? data.opinion : 0f;
        }

        public float GetFamiliarity(string agentEntityName)
        {
            return _currentRelationships.TryGetValue(agentEntityName, out var data) ? data.familiarity : 0f;
        }

        public void ModifyOpinion(string agentEntityName, float delta)
        {
            if (!_currentRelationships.TryGetValue(agentEntityName, out var data)) return;

            var previous = data.opinion;
            data.opinion = Mathf.Clamp(data.opinion + delta, -maxOpinion, maxOpinion);
            data.lastInteractionTime = Time.time;

            if (Mathf.Abs(data.opinion - previous) > 0.01f)
                OnOpinionChanged?.Invoke(agentEntityName, data.opinion);
        }
        
        public void ModifyFamiliarity(string agentEntityName, float delta)
        {
            if (!_currentRelationships.TryGetValue(agentEntityName, out var data)) return;
            
            var previous = data.opinion;
            data.familiarity = Mathf.Clamp(data.familiarity + delta, -maxFamiliarity, maxFamiliarity);
            data.lastInteractionTime = Time.time;
            
            if (Mathf.Abs(data.opinion - previous) > 0.01f)
                OnFamiliarityChanged?.Invoke(agentEntityName, data.familiarity);
        }

        /// <summary>
        /// Familiarity grows passively just by being nearby.
        /// </summary>
        public void IncreaseFamiliarity(string agentEntityName, float deltaTime)
        {
            if (!_currentRelationships.TryGetValue(agentEntityName, out var data)) return;

            data.totalTimeNearby += deltaTime;
            data.familiarity = Mathf.Min(data.familiarity + familiarityGainRate * deltaTime, maxFamiliarity);
        }

        /// <summary>
        /// Tag a memory onto a relationship for later consideration.
        /// </summary>
        public void AddMemoryTag(string agentEntityName, string tag)
        {
            if (_currentRelationships.TryGetValue(agentEntityName, out var data))
                data.memoryTags.Add(tag);
        }

        public bool HasRelationship(string agentEntityName)
        {
            return _currentRelationships.ContainsKey(agentEntityName);
        }

        public RelationshipData GetRelationship(string agentEntityName)
        {
            return _currentRelationships.GetValueOrDefault(agentEntityName);
        }

        public Dictionary<string, RelationshipData> GetAllRelationships()
        {
            return _currentRelationships;
        }
    }
}