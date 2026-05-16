using UnityEngine;

namespace AI.Strategies.Location
{
    public abstract class LocationStrategy : ScriptableObject
    {
        public abstract Vector3 GetLocation(GoapAgent agent, AgentAction action);
    }
}