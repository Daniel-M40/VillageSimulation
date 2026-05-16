using System;
using AI;
using Components.Blackboard.Stats;
using Components.Relationship;
using Components.Thoughts;
using Components.Traits;
using Components.Traits.Components.Traits;
using Level.World;
using SmartObjects;
using UnityEngine;
using Utilities;
using Random = UnityEngine.Random;

namespace Entities.Villager
{
    [RequireComponent(typeof(StatsComponent))]
    [RequireComponent(typeof(ThoughtsComponent))]
    [RequireComponent(typeof(TraitsComponent))]
    [RequireComponent(typeof(RelationshipComponent))]
    [RequireComponent(typeof(GoapAgent))]
    public class VillagerAI : BaseEntity
    {
        private VillageSmartObject _villageRef;
        
        //Events
        public event Action OnTaskStart;
        public event Action OnTaskCompleted;
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        protected override void Start()
        {
            base.Start();

            if (_villageRef)
            {
                foreach (var pair in _villageRef.GetAllValues())
                {
                    var villageData = pair.Value;
                    GoapContext.SetData(villageData.GetName(), villageData.GetCurrentValueNormalised());

                    GoapAgent.AddToBlackboard(villageData);
                }
            }
            
            statsComponent.OnValueEmpty += OnStatEmpty;
        }

        // Update is called once per frame
        private void FixedUpdate()
        {
            if (!IsAlive) return;

            UpdateContext();
        }

        protected override void UpdateContext()
        {
            if (_villageRef == null)
            {
                Debug.LogError($"{nameof(VillageSmartObject)} is null");
                Destroy(gameObject);
                return;
            }

            base.UpdateContext();

            //set local copy of village data to use in considerations
            foreach (var pair in _villageRef.GetAllValues())
            {
                var villageData = pair.Value;
                GoapContext.SetData(villageData.GetName(), villageData.GetCurrentValueNormalised());
            }
        }

        protected virtual void OnOnTaskStart()
        {
            OnTaskStart?.Invoke();
        }

        protected virtual void OnOnTaskCompleted()
        {
            OnTaskCompleted?.Invoke();
        }

        public void SetVillage(VillageSmartObject villageSmartObject)
        {
            _villageRef = villageSmartObject;
        }

        public VillageSmartObject GetVillage()
        {
            return _villageRef;
        }

        private void OnStatEmpty(string statName)
        {
            //load stat
            var stat = statsComponent.Get(statName);

            //check if it causes death
            if (stat == null) return;
            
            //kill the entity
            if (stat.CausesDeathWhenEmpty())
            {
                Die();
            }
        }

        protected override void Die()
        {
            //TODO PLAY ANY ANIMATIONS ETC.
            base.Die();
        }
    }
}