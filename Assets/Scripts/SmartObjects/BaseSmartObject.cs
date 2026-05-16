using System;
using System.Linq;
using AI;
using AI.Data;
using Level.World;
using SmartObjects.Behaviours;
using UnityEngine;

namespace SmartObjects
{
    public class BaseSmartObject : MonoBehaviour, ISmartObject
    {
        [Header("Smart Object Configuration")] [SerializeField]
        protected string objectName = "Base Object";

        // What TYPE this is
        [SerializeField] protected StringKey objectType;

        public Action<BaseSmartObject> OnSmartObjectDestroyed;
        public bool requiresReservation { get; set; } = true;

        public Guid InstanceId { get; private set; }
        public string ObjectName => objectName;
        public StringKey ObjectType => objectType;
        public Transform Transform => transform;

        private ISmartObjectBehaviour[] _behaviours;

        #region Lifecycle

        protected virtual void Awake()
        {
            InstanceId = Guid.NewGuid();
            _behaviours = GetComponents<ISmartObjectBehaviour>();
        }

        protected virtual void Start()
        {
            if (!Application.isPlaying) return;
            RegisterWithWorld();
        }

        protected virtual void OnDestroy()
        {
            if (!Application.isPlaying) return;
            UnregisterFromWorld();
            OnSmartObjectDestroyed?.Invoke(this);
            OnSmartObjectDestroyed = null;
        }

        #endregion

        public void OnActionStart(string actionName, GoapAgent agent)
        {
            foreach (var b in _behaviours)
                if (b.CanHandle(actionName)) b.OnActionStart(actionName, agent, this);
        }

        public void OnActionComplete(string actionName, GoapAgent agent)
        {
            foreach (var b in _behaviours)
                if (b.CanHandle(actionName)) b.OnActionComplete(actionName, agent, this);
        }

        public bool IsReservable()
        {
            if (_behaviours == null || _behaviours.Length == 0) return requiresReservation;
            return requiresReservation && _behaviours.All(b => b.CanReserve());
        }

        private void RegisterWithWorld()
        {
            if (GoapWorldRegistry.Instance != null)
                GoapWorldRegistry.Instance.RegisterSmartObject(this);
            else
                Debug.LogError($"[{objectName}] GoapWorldRegistry not found in scene.");
        }

        private void UnregisterFromWorld()
        {
            GoapWorldRegistry.Instance?.UnregisterSmartObject(this);
        }
    }
}
