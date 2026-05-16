using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using AI.Data;
using JetBrains.Annotations;
using UnityEngine;
using Random = UnityEngine.Random;

namespace AI.Sensors
{
    [RequireComponent(typeof(CircleCollider2D))] // needs two CircleCollider2Ds
    public class AgentSensorAI : BaseAISensor<int, GoapAgent>
    {
        public int InstanceID { get; set; }

        public float nearByDetectionRadius = 2f;
        public float observeTimerTriggerSeconds = 60f;

        public List<string> targetTags = new();

        private CircleCollider2D observeCollider;

        [CanBeNull] private CountdownTimer _observeTimer = null!;

        public event Action<GoapAgent> OnAgentDiscovered;
        public event Action<GoapAgent> OnAgentLost;
        public event Action<GoapAgent> OnAgentObserved;

        protected override void Start()
        {
            base.Start();

            // Set up the second collider for observe radius
            CircleCollider2D[] colliders2d = GetComponents<CircleCollider2D>();
            if (colliders2d.Length > 1)
            {
                observeCollider = colliders2d[1];
                observeCollider.isTrigger = true;
                observeCollider.radius = nearByDetectionRadius;
            }

            _observeTimer = new CountdownTimer(observeTimerTriggerSeconds + Random.Range(-10f, 10f));
            _observeTimer.Start();
            _observeTimer.OnTimerStop += CheckAgentsInObserveRadius;
        }

        private void Update()
        {
            _observeTimer?.Tick(Time.deltaTime);
        }

        protected override int GetKey(GoapAgent obj) => obj.GetInstanceID();

        protected override bool ShouldTrack(GoapAgent agent)
        {
            if (agent.GetInstanceID() == InstanceID) return false;
            if (GetAllFoundItems().Any(a => a.GetInstanceID() == agent.GetInstanceID())) return false;
            return agent.EntityName != null && targetTags.Any(agent.CompareTag);
        }

        protected override void DiscoverObject(GoapAgent agent)
        {
            base.DiscoverObject(agent);
            agent.OnGoapAgentDisabled += HandleObjectDestroyed;
            OnAgentDiscovered?.Invoke(agent);
        }

        protected override void LoseObject(GoapAgent agent)
        {
            agent.OnGoapAgentDisabled -= HandleObjectDestroyed;
            OnAgentLost?.Invoke(agent);
            base.LoseObject(agent);
        }

        private void CheckAgentsInObserveRadius()
        {
            var colliders = Physics2D.OverlapCircleAll(transform.position, nearByDetectionRadius);
            foreach (var c in colliders)
            {
                var agent = c.GetComponent<GoapAgent>();
                if (agent != null)
                {
                    OnAgentObserved?.Invoke(agent);
                }
            }

            _observeTimer.Start();
        }

        #region PUBLIC METHODS

        public List<GoapAgent> GetNearbyAgents()
        {
            return GetAllFoundItems()
                .Where(x => Vector3.Distance(transform.position, x.transform.position) <= nearByDetectionRadius)
                .ToList();
        }

        public List<GoapAgent> GetAgentsWithTraits(StringKey traitKey)
        {
            return GetAllFoundItems().FindAll(x => x.GetTraitComponent().HasTrait(traitKey));
        }

        #endregion
    }
}