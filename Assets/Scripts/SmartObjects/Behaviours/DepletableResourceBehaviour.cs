using AI;
using UnityEngine;

namespace SmartObjects.Behaviours
{
    /// <summary>
    /// Decrements a finite resource count on each action completion.
    /// Destroys the owner GameObject when the resource is exhausted.
    /// If an IDepletionCondition component exists on the same GameObject,
    /// depletion is gated on that condition (e.g. GrowthCycleBehaviour).
    /// </summary>
    public class DepletableResourceBehaviour : MonoBehaviour, ISmartObjectBehaviour
    {
        [Header("Resource Config")]
        [SerializeField] private int resourceAmount = 10;

        private IDepletionCondition _depletionCondition;

        private void Awake()
        {
            _depletionCondition = GetComponent<IDepletionCondition>();
        }

        public bool CanHandle(string actionName) =>
            _depletionCondition == null || _depletionCondition.CanDeplete();

        public bool CanReserve() => true;

        public void OnActionStart(string actionName, GoapAgent agent, BaseSmartObject owner) { }

        public void OnActionComplete(string actionName, GoapAgent agent, BaseSmartObject owner)
        {
            if (!owner.gameObject)
            {
                Debug.LogError($"Agent {agent.name} accessing destroyed game object");
                return;
            }

            resourceAmount--;

            if (resourceAmount > 0) return;

            var onDeplete = owner.GetComponent<IOnDeplete>();
            if (onDeplete != null)
                onDeplete.OnDeplete(actionName);   // entity handles its own death (e.g. AnimalEntity)
            else
                Destroy(owner.gameObject);         // static resource (tree, etc.) — destroy directly
        }
    }
}
