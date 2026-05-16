using AI;
using Entities.Villager;
using UnityEngine;

namespace SmartObjects.Behaviours
{
    /// <summary>
    /// Decreases a named resource on the village blackboard when an action completes.
    /// Attach alongside BaseSmartObject on storage-type prefabs (e.g. food storage).
    /// </summary>
    public class StorageConsumerBehaviour : MonoBehaviour, ISmartObjectBehaviour
    {
        [Header("Storage Config")]
        [SerializeField] private float decreasePerUse = 10f;
        [SerializeField] private string resourceName = "Food Resource";

        public bool CanHandle(string actionName) => true;
        public bool CanReserve() => true;

        public void OnActionStart(string actionName, GoapAgent agent, BaseSmartObject owner) { }

        public void OnActionComplete(string actionName, GoapAgent agent, BaseSmartObject owner)
        {
            Debug.Log($"[{owner.gameObject.name}] Storage Resource Complete.");

            var village = agent.GetComponent<VillagerAI>().GetVillage();
            var villageData = village.GetVillageData();

            if (villageData != null && villageData.TryGetValue(resourceName, out var resource))
            {
                resource.Decrease(decreasePerUse);
                Debug.Log($"[{owner.gameObject.name}] {agent.EntityName} consumed {decreasePerUse} resource. Remaining: {resource.GetCurrentValue()}");
            }
            else
            {
                Debug.LogWarning($"[{owner.gameObject.name}] Could not access {resourceName} from village data.");
            }
        }
    }
}
