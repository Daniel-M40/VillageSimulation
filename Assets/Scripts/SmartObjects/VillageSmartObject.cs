using System.Collections.Generic;
using Components.Blackboard;
using SmartObjects.Behaviours;
using UnityEngine;

namespace SmartObjects
{
    /// <summary>
    /// Facade that provides typed access to village-level data.
    /// Behaviour logic (spawning, decay, detection) lives in sibling components:
    /// VillagerSpawnerBehaviour, ResourceDecayBehaviour, ResourceDetectionBehaviour.
    /// VillagerAI.GetVillage() returns this component.
    /// </summary>
    public class VillageSmartObject : BaseSmartObject
    {
        private BlackboardComponent villageData;

        public int Population => GetComponent<VillagerSpawnerBehaviour>()?.Population ?? 0;
        public int WoodStorage => (int)villageData.Get("TreeResource").currentValue;
        public int FoodStorage => (int)villageData.Get("FoodResource").currentValue;

        protected override void Start()
        {
            base.Start();
            if (!Application.isPlaying) return;

            villageData = GetComponent<BlackboardComponent>();
        }

        public Dictionary<string, BlackboardInstance> GetVillageData()
        {
            return villageData?.GetAllValues();
        }

        public Dictionary<string, BlackboardInstance> GetAllValues()
        {
            return GetVillageData();
        }

        public void SetVillageAmount(int population)
        {
            GetComponent<VillagerSpawnerBehaviour>()?.SetVillageAmount(population);
        }
    }
}
