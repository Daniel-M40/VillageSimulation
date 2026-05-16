using System.Collections.Generic;
using AI;
using Entities.Villager;
using UnityEngine;

namespace SmartObjects.Behaviours
{
    /// <summary>
    /// Awards food to the hunting villager's village when this object is acted upon
    /// by a "Hunt Animal" action. Same to StorageConsumerBehaviour (which decreases
    /// village resources); this one increases FoodResource on a successful kill.
    /// </summary>
    public class FoodSourceBehaviour : MonoBehaviour, ISmartObjectBehaviour
    {
        [SerializeField] private float foodReward = 20f;
        [SerializeField] private string foodResourceKey = "FoodResource";

        /// <summary>
        /// Global multiplier applied to all hunting rewards. Set by WorldEventEffectHandler
        /// during events like animal_plague. Defaults to 1 (no change).
        /// </summary>
        public static float GlobalRewardMultiplier = 1f;

        // Only handle the hunt action which avoids accidental food reward from other action types
        public bool CanHandle(string actionName) => actionName == "Hunt Animal";
        public bool CanReserve() => true;

        public void OnActionStart(string actionName, GoapAgent agent, BaseSmartObject owner) { }

        public void OnActionComplete(string actionName, GoapAgent agent, BaseSmartObject owner)
        {
            var village = agent.GetComponent<VillagerAI>()?.GetVillage();
            if (village == null)
            {
                Debug.LogWarning($"[{nameof(FoodSourceBehaviour)}] Hunter '{agent.EntityName}' has no village — food reward lost.");
                return;
            }

            var foodEntry = village.GetAllValues().GetValueOrDefault(foodResourceKey);
            if (foodEntry == null)
            {
                Debug.LogWarning($"[{nameof(FoodSourceBehaviour)}] Village missing blackboard key '{foodResourceKey}'.");
                return;
            }

            foodEntry.Increase(foodReward * GlobalRewardMultiplier);
        }
    }
}
