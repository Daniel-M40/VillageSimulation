using System.Collections.Generic;
using AI;
using Entities;
using Entities.Villager;
using Event;
using Event.Data;
using Level;
using UnityEngine;

namespace SmartObjects.Behaviours
{
    /// <summary>
    /// Spawns and tracks villagers for a village smart object.
    /// Attach alongside VillageSmartObject on the village prefab.
    /// </summary>
    public class VillagerSpawnerBehaviour : MonoBehaviour, ISmartObjectBehaviour
    {
        [Header("Villager Config")]
        [SerializeField] private GameObject villagerPrefab;
        [SerializeField] private int villageAmount = 10;

        private readonly List<VillagerAI> _villagers = new();

        public int Population => _villagers.Count;

        private void Start()
        {
            var village = GetComponent<VillageSmartObject>();
            SpawnVillagers(village);
        }

        private void SpawnVillagers(VillageSmartObject village)
        {
            for (var i = 0; i < villageAmount; i++)
            {
                var villagerGameObject = Instantiate(villagerPrefab, transform.position, Quaternion.identity);
                var villager = villagerGameObject.GetComponent<VillagerAI>();
                
                villager.SetVillage(village);
                _villagers.Add(villager);
                villager.OnDeath += OnVillagerDeath;
            }
        }

        private void OnVillagerDeath(BaseEntity villager)
        {
            if (!villager) return;

            villager.OnDeath -= OnVillagerDeath;
            _villagers.Remove(villager as VillagerAI);

            if (GameConfigManager.Instance && GameConfigManager.Instance.GetGameConfig() != null)
                GameConfigManager.Instance.GetGameConfig().amountVillagersPerVillager -= 1;

            // Capture position before Destroy
            var deathPosition = villager.transform.position;

            var builder = new EventBuilder()
                .Template("villager_death")
                .With("name", villager.FullName)
                .With("cause", villager.GetCauseOfDeath())
                .With("position", deathPosition);

            EventManager.Instance?.Fire(builder);

            Destroy(villager.gameObject);
        }

        public bool CanHandle(string actionName) => false;
        public bool CanReserve() => true;
        public void OnActionStart(string actionName, GoapAgent agent, BaseSmartObject owner) { }
        public void OnActionComplete(string actionName, GoapAgent agent, BaseSmartObject owner) { }

        public void SetVillageAmount(int population) => villageAmount = population;
    }
}
