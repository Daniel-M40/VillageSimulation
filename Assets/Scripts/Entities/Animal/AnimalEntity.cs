using System.Linq;
using AI;
using Components.Blackboard.Stats;
using Enum;
using SmartObjects.Behaviours;
using UnityEngine;

namespace Entities.Animal
{
    /// <summary>
    /// GOAP entity for animals. Extends BaseEntity with animal-specific stats
    /// (Health, Hunger) and implements IOnDeplete so DepletableResourceBehaviour
    /// calls Die() instead of Destroy() when the animal is hunted.
    /// </summary>
    [RequireComponent(typeof(StatsComponent))]
    public class AnimalEntity : BaseEntity, IOnDeplete
    {
        public override EEntityType Type => EEntityType.Animal;

        protected override void Start()
        {
            base.Start();
            statsComponent.OnValueEmpty += OnStatEmpty;
        }

        protected override void UpdateContext()
        {
            // No village data — sync own stats and world data only (handled by base).
            base.UpdateContext();

            // Detect nearby hunters and write ThreatLevel into the GOAP context.
            // IsPerformingAction filters to actual hunters — other nearby animals return false.
            var threat = GoapAgent.Context.agentSensor.GetAllFoundItems()
                .Any(a => a.IsPerformingAction("Hunt Animal"));

            GoapAgent.Context.SetData("ThreatLevel", threat ? 0f : 1f);
        }

        /// <summary>
        /// Called by DepletableResourceBehaviour when resourceAmount reaches 0.
        /// Sets cause of death and triggers the death sequence.
        /// </summary>
        public void OnDeplete(string cause)
        {
            statsComponent.causeOfDeath = cause;
            Die();
        }

        private void OnStatEmpty(string statName)
        {
            var stat = statsComponent.Get(statName);
            if (stat != null && stat.CausesDeathWhenEmpty())
                Die();
        }

        protected override void Die()
        {
            // sets IsAlive = false, fires OnDeath event
            base.Die();          
            Destroy(gameObject); 
        }
    }
}
