using System;
using Level;
using UnityEngine;

namespace AI.Strategies.Location
{
    [CreateAssetMenu(menuName = "LocationStrategy/Reserved Object Location")]
    public class ReservedObjectLocationStrategy : LocationStrategy
    {
        public override Vector3 GetLocation(GoapAgent goapAgent, AgentAction action)
        {
            if (action is null)
            {
                Debug.LogWarning($"[{nameof(ReservedObjectLocationStrategy)}] Null action passed for agent '{goapAgent.EntityName}'.");
                return Vector3.zero;
            }

            if (action.ReservationId == Guid.Empty)
            {
                var closestObject = goapAgent.Context.smartObjectSensor
                    .GetClosestObjectOfType(action.RequiredObjectType);

                if (closestObject?.transform != null)
                    return closestObject.transform.position;
            }
            else
            {
                var reservedObject = ReservationManager.Instance
                    .GetReservedObject(action.ReservationId);

                if (reservedObject?.Transform != null)
                    return reservedObject.Transform.position;
            }

            Debug.LogWarning($"[{nameof(ReservedObjectLocationStrategy)}] Could not resolve location for action '{action.Name}' " +
                             $"(type: '{action.RequiredObjectType?.name}') on agent '{goapAgent.EntityName}'.");
            
            return Vector3.zero;
        }
    }
}