using AI;
using Components.Blackboard;
using UnityEngine;

namespace SmartObjects.Behaviours
{
    /// <summary>
    /// Periodically decays village blackboard resources (TreeResource, FoodResource).
    /// Attach alongside VillageSmartObject on the village prefab.
    /// </summary>
    public class ResourceDecayBehaviour : MonoBehaviour, ISmartObjectBehaviour
    {
        [Header("Decay Config")]
        [SerializeField] private float resourceDecayAmount = 1f;
        [SerializeField] private Vector2 resourceDecayTimeRange = new Vector2(1f, 5f);

        private CountdownTimer _resourceDecayTimer;
        private BlackboardComponent _blackboard;

        private void Start()
        {
            _blackboard = GetComponent<BlackboardComponent>();

            _resourceDecayTimer = new CountdownTimer(Random.Range(resourceDecayTimeRange.x, resourceDecayTimeRange.y));
            _resourceDecayTimer.OnTimerStop += OnDecayTick;
            _resourceDecayTimer.Start();
        }

        private void FixedUpdate()
        {
            _resourceDecayTimer.Tick(Time.fixedDeltaTime);
        }

        private void OnDecayTick()
        {
            if (!_blackboard) return;

            var treeResource = _blackboard.Get("TreeResource");
            treeResource?.Decrease(resourceDecayAmount * Time.deltaTime);

            var foodResource = _blackboard.Get("FoodResource");
            foodResource?.Decrease(resourceDecayAmount * 0.3f * Time.deltaTime);

            _resourceDecayTimer.Time = Random.Range(resourceDecayTimeRange.x, resourceDecayTimeRange.y);
            _resourceDecayTimer.Reset();
            _resourceDecayTimer.Start();
        }

        public bool CanHandle(string actionName) => false;
        public bool CanReserve() => true;
        public void OnActionStart(string actionName, GoapAgent agent, BaseSmartObject owner) { }
        public void OnActionComplete(string actionName, GoapAgent agent, BaseSmartObject owner) { }
    }
}
