using System.Linq;
using Level.World;
using UnityEngine;

namespace AI.Strategies.Location
{
    /// <summary>
    /// Returns a position directly away from the nearest agent actively performing
    /// a "Hunt Animal" action. Other nearby agents (e.g. other animals) are ignored.
    /// Validates the candidate position against IsInBounds before returning; falls back
    /// to current position if the flee point would exit the tilemap.
    /// </summary>
    [CreateAssetMenu(menuName = "LocationStrategy/Flee Location")]
    public class FleeLocationStrategy : LocationStrategy
    {
        [SerializeField] private float fleeDistance = 15f;

        public override Vector3 GetLocation(GoapAgent goapAgent, AgentAction action)
        {
            // Only flee from agents actively hunting — filters out other animals in sensor range
            var threats = goapAgent.Context.agentSensor.GetAllFoundItems()
                .Where(a => a.IsPerformingAction("Hunt Animal"))
                .ToList();

            if (threats.Count == 0)
                return goapAgent.transform.position;

            // Flee from the nearest active hunter
            var nearest = threats
                .OrderBy(t => Vector3.Distance(goapAgent.transform.position, t.transform.position))
                .First();

            var awayDir = (goapAgent.transform.position - nearest.transform.position).normalized;

            var candidate = goapAgent.transform.position + new Vector3(awayDir.x, awayDir.z, 0) * fleeDistance;

            // stay put at map edge rather than going out of bounds
            return GoapWorldRegistry.Instance.IsInBounds(candidate)
                ? candidate
                : goapAgent.transform.position;   
        }
    }
}
