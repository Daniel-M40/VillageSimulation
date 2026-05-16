using System;
using System.Collections.Generic;
using System.Linq;
using AI.Data;
using SmartObjects;
using UnityEngine;

namespace AI.Sensors
{
    public class SmartObjectSensorAI : BaseAISensor<Guid, BaseSmartObject>
    {
        public List<StringKey> targetTags = new();

        public Action<StringKey, BaseSmartObject> OnObjectDiscovered;
        public Action<StringKey, BaseSmartObject> OnObjectLost;
        public Action OnSensorInit;

        protected override void Start()
        {
            base.Start();
            OnSensorInit?.Invoke();
        }

        protected override Guid GetKey(BaseSmartObject obj) => obj.InstanceId;

        protected override bool ShouldTrack(BaseSmartObject smartObject)
        {
            if (GetAllFoundItems().Any(o => o.InstanceId == smartObject.InstanceId)) return false;
            if (smartObject.ObjectType == null) return false;
            return targetTags.Any(tag => tag == smartObject.ObjectType);
        }

        protected override void DiscoverObject(BaseSmartObject smartObject)
        {
            base.DiscoverObject(smartObject);
            smartObject.OnSmartObjectDestroyed += HandleObjectDestroyed;
            OnObjectDiscovered?.Invoke(smartObject.ObjectType, smartObject);
        }

        protected override void LoseObject(BaseSmartObject smartObject)
        {
            smartObject.OnSmartObjectDestroyed -= HandleObjectDestroyed;
            OnObjectLost?.Invoke(smartObject.ObjectType, smartObject);
            base.LoseObject(smartObject);
        }

        #region PUBLIC METHODS

        public List<BaseSmartObject> GetKnownObjectsByType(StringKey objectType)
        {
            return GetAllFoundItems()
                .Where(obj => obj.ObjectType == objectType)
                .ToList();
        }

        public BaseSmartObject GetClosestObjectOfType(StringKey objectType)
        {
            var objects = GetKnownObjectsByType(objectType);
            if (objects.Count == 0) return null;

            return objects
                .OrderBy(obj => Vector3.Distance(transform.position, obj.Transform.position))
                .First();
        }

        public bool KnowsAboutType(StringKey objectType)
        {
            return GetAllFoundItems().Any(obj => obj.ObjectType == objectType);
        }

        #endregion
    }
}