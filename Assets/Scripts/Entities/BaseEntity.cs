using System;
using AI;
using Components.Blackboard.Stats;
using Components.Movement;
using Components.Relationship;
using Components.Thoughts;
using Components.Traits.Components.Traits;
using Enum;
using Level.World;
using UnityEngine;
using Utilities;
using Random = UnityEngine.Random;

namespace Entities
{
    public class BaseEntity : MonoBehaviour, IEntity
    {
        protected GoapAgent GoapAgent;
        protected GoapContext GoapContext;
        private bool Initialised { get; set; }
        
        protected internal string FirstName { get; private set; }
        protected internal string LastName { get; private set; }
        protected internal string FullName => $"{FirstName} {LastName}";

        protected StatsComponent statsComponent { get; set; }
        protected ThoughtsComponent thoughtsComponent { get; set; }
        protected TraitsComponent traitsComponent { get; set; }
        protected RelationshipComponent relationshipComponent { get; set; }
        protected MovementComponent movementComponent { get; set; }
        
        //BASE PROPERTIES
        public int EntityId => gameObject.GetEntityId();
        public virtual EEntityType Type => EEntityType.Villager;
        public GameObject GameObject => gameObject;
        public Transform Transform => transform;

        //FLAGS
        public bool IsAlive { get; set; } = true;
        
        //EVENTS
        public event Action<BaseEntity> OnDeath;

        #region Lifecycle
        
        protected virtual void Start()
        {
            statsComponent = GetComponent<StatsComponent>();
            thoughtsComponent = GetComponent<ThoughtsComponent>();
            traitsComponent = GetComponent<TraitsComponent>();
            relationshipComponent = GetComponent<RelationshipComponent>();
            movementComponent = GetComponent<MovementComponent>();
            
            GoapAgent = GetComponent<GoapAgent>();

            GoapContext = GoapAgent.Context;

            //set owner name so we dont add ourselves
            relationshipComponent?.SetOwner(GoapAgent.EntityName);
            
            SetupWorldBeliefs();

            FullName fullName = RandomNameGenerator.Instance?.GenerateRandomName() ?? new FullName();
            FirstName =  fullName.firstName;
            LastName = fullName.lastName;

            GoapAgent.SetAgentName(FullName, GetEntityType());
            gameObject.name = FullName;
            
            movementComponent.MovementSpeed += Random.Range(-9, -3);
            
            Initialised = true;
        }

        private string GetEntityType()
        {
            return Type switch
            {
                EEntityType.Animal => "Animal",
                EEntityType.Villager => "Villager",
                EEntityType.Enemy => "Enemy",
                EEntityType.HostileVillager => "HostileVillager",
                EEntityType.NeutralNPC => "NeutralNPC",
                _ => throw new ArgumentOutOfRangeException()
            };
        }

        protected virtual void FixedUpdate()
        {
            //if the entity hasn't init or is dead then don't update the blackboard values
            if (!Initialised || !IsAlive) return;

            UpdateContext();
        }
        
        #endregion
        
        private void SetupWorldBeliefs()
        {
            if (GoapWorldRegistry.Instance == null) return;

            if (statsComponent != null)
                foreach (var stat in statsComponent.GetAllValues().Values) GoapAgent.AddToBlackboard(stat);

            foreach (var worldValue in GoapWorldRegistry.Instance.GetWorldData().Values)
                GoapAgent.AddToBlackboard(worldValue);
        }

        /// <summary>
        /// World data like time and base stats from stats component
        /// </summary>
        protected virtual void UpdateContext()
        {
            if (statsComponent != null)
                foreach (var stat in statsComponent.GetAllValues().Values)
                {
                    GoapContext.SetData(stat.GetName(), stat.GetCurrentValueNormalised());

                    if (stat.DebugLog())
                        Debug.Log($"{stat.GetName()}: {stat.GetCurrentValueNormalised()} ({stat.GetCurrentValue()})");
                }

            if (GoapWorldRegistry.Instance != null)
                foreach (var worldValue in GoapWorldRegistry.Instance.GetWorldData().Values)
                    GoapContext.SetData(worldValue.GetName(), worldValue.GetCurrentValueNormalised());
        }

        protected virtual void Die()
        {
            IsAlive = false;

            OnDeath?.Invoke(this);
        }

        /// <summary>
        /// Get most recent action that has inflicted damage to the villager
        /// </summary>
        /// <returns></returns>
        public string GetCauseOfDeath()
        {
            return statsComponent.causeOfDeath == null ? "by Poor Health" : $"by {statsComponent.causeOfDeath}";
        }
    }
}