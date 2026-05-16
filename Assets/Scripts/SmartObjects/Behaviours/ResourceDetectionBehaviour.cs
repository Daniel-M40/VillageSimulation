using System.Linq;
using AI;
using AI.Data;
using Level.World;
using UnityEngine;

namespace SmartObjects.Behaviours
{
    /// <summary>
    /// Periodically calculates tree density around the village.
    /// Attach alongside VillageSmartObject on the village prefab.
    /// TODO: OPTIMISE — use spatial partitioning rather than full registry scan.
    /// </summary>
    public class ResourceDetectionBehaviour : MonoBehaviour, ISmartObjectBehaviour
    {
        [Header("Detection Config")]
        [SerializeField] private StringKey treeType;
        [SerializeField] private float treeRadius;

        private CountdownTimer _resourcesDetectionTimer;

        private void Start()
        {
            _resourcesDetectionTimer = new CountdownTimer(Random.Range(60, 120));
            _resourcesDetectionTimer.OnTimerStop += OnDetectionTick;
            _resourcesDetectionTimer.Start();
        }

        private void FixedUpdate()
        {
            _resourcesDetectionTimer.Tick(Time.fixedDeltaTime);
        }

        private void OnDetectionTick()
        {
            // Tree density calculation reserved for future use
            // var density = CalculateTreeDensityAroundPosition(transform.position, treeRadius);
            _resourcesDetectionTimer.Start();
        }

        private float CalculateTreeDensityAroundPosition(Vector3 position, float radius)
        {
            var treesInWorld = GoapWorldRegistry.Instance.GetObjectsByType(treeType.name);
            var treesInRange = treesInWorld
                .Select(tree => Vector3.Distance(tree.transform.position, position))
                .Count(distance => distance <= radius);

            var area = Mathf.PI * radius * radius;
            return treesInRange / area;
        }

        public bool CanHandle(string actionName) => false;
        public bool CanReserve() => true;
        public void OnActionStart(string actionName, GoapAgent agent, BaseSmartObject owner) { }
        public void OnActionComplete(string actionName, GoapAgent agent, BaseSmartObject owner) { }
    }
}
