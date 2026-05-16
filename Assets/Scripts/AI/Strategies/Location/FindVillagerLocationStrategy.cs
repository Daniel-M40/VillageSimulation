using System;
using Level;
using UnityEngine;

namespace AI.Strategies.Location
{
    [CreateAssetMenu(menuName = "LocationStrategy/Find Villager Location Strategy")]
    public class FindVillagerLocationStrategy : LocationStrategy
    {
        public override Vector3 GetLocation(GoapAgent goapAgent, AgentAction action)
        {
            if (action is null)
                return new Vector3();

            //this will be used for social interactions
            // Store the chosen target on context so the action/strategy can use it
            var bestAgent = goapAgent.Context.GetData<GoapAgent>("social_target");
            
            // If no reservation, get the nearest object of required type
            if (bestAgent == null) return new Vector3();

            // Otherwise use the transform of the goap agent
            return bestAgent.transform.position;
        }
    }
}