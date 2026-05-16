using System.Linq;
using Level.World;
using MapGenerationSystem;
using UnityEngine;

namespace AI.Strategies.Location
{
    [CreateAssetMenu(menuName = "LocationStrategy/Random Location")]
    public class RandomLocationStrategy : LocationStrategy
    {
        public Vector2 range = new Vector2(10f, 20f);
        
        private float searchRangeX = 0;
        private float searchRangeY = 0;
        
        public EBiomeType[] specificBiomes;
        
        public override Vector3 GetLocation(GoapAgent goapAgent, AgentAction action)
        {
            if (action is null)
                return Vector3.zero;
            
            if (specificBiomes == null || specificBiomes.Length == 0)
            {
                const int maxAttempts = 20;
                for (var i = 0; i < maxAttempts; i++)
                {
                    var candidate = GetRandomLocation(goapAgent);
                    if (GoapWorldRegistry.Instance.IsInBounds(candidate))
                        return candidate;
                }

                Debug.LogWarning($"[{nameof(RandomLocationStrategy)}] Could not find in-bounds position " +
                                 $"for '{goapAgent.EntityName}' after {maxAttempts} attempts.");
                return goapAgent.transform.position;
            }
            else
            {
                const int maxAttempts = 50;
                var attempts = 0;
                searchRangeX = range.x;
                searchRangeY = range.y;
                while (attempts++ < maxAttempts)
                {
                    var candidate = GetRandomLocation(goapAgent);

                    if (!GoapWorldRegistry.Instance.IsInBounds(candidate)) continue;

                    var biomeType = GoapWorldRegistry.Instance.GetBiomeAtWorldPosition(candidate);
                    if (specificBiomes != null && specificBiomes.Contains(biomeType) && candidate != goapAgent.transform.position)
                    {
                        return candidate;
                    }

                    // Expand search radius and keep trying
                    searchRangeX += 1f;
                    searchRangeY += 1f;
                }

                Debug.LogWarning($"[{nameof(RandomLocationStrategy)}] Could not find a matching biome position " +
                                 $"for '{goapAgent.EntityName}' after {maxAttempts} attempts.");
                
                return goapAgent.transform.position;
            }
        }

        private Vector3 GetRandomLocation(GoapAgent goapAgent)
        {
            // Random point outside 10m radius
            var randomDir = Random.insideUnitCircle.normalized;
            var distance = Random.Range(searchRangeX, searchRangeY);
            var offset = new Vector3(randomDir.x, randomDir.y, 0) * distance;

            var validPosition = goapAgent.transform.position + offset;

            return validPosition;
        }
    }
}