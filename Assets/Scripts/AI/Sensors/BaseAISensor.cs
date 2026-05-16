using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace AI.Sensors
{
    [RequireComponent(typeof(CircleCollider2D))]
    public abstract class BaseAISensor<TKey, TValue> : MonoBehaviour where TValue : Component
    {
        public float detectionRadius = 10f;

        private CircleCollider2D detectionCollider;
        private readonly Dictionary<TKey, TValue> foundObjects = new();

        protected virtual void Start()
        {
            detectionCollider = GetComponent<CircleCollider2D>();
            detectionCollider.isTrigger = true;
            detectionCollider.radius = detectionRadius;

            // Initial scan
            var colliders = Physics2D.OverlapCircleAll(transform.position, detectionRadius);
            foreach (var c in colliders)
            {
                var obj = c.GetComponent<TValue>();
                if (obj != null && ShouldTrack(obj)) DiscoverObject(obj);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            var obj = other.GetComponent<TValue>();
            if (obj != null && ShouldTrack(obj)) DiscoverObject(obj);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            var obj = other.GetComponent<TValue>();
            if (obj != null) LoseObject(obj);
        }

        protected abstract bool ShouldTrack(TValue obj);
        protected abstract TKey GetKey(TValue obj);

        protected virtual void DiscoverObject(TValue obj)
        {
            foundObjects[GetKey(obj)] = obj;
        }

        protected virtual void LoseObject(TValue obj)
        {
            foundObjects.Remove(GetKey(obj));
        }

        protected void HandleObjectDestroyed(TValue obj)
        {
            LoseObject(obj);
        }

        #region PUBLIC METHODS

        public List<TValue> GetAllFoundItems()
        {
            return foundObjects.Values.ToList();
        }

        public TValue GetClosest()
        {
            var items = GetAllFoundItems();
            if (items.Count == 0) return null;

            return items
                .OrderBy(obj => Vector3.Distance(transform.position, obj.transform.position))
                .First();
        }

        #endregion
    }
}