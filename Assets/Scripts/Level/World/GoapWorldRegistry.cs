using System.Collections.Generic;
using AI.Data;
using Components.Blackboard;
using Components.Thoughts.Data;
using Event.Data;
using MapGenerationSystem;
using SmartObjects;
using UnityEngine;
using UnityEngine.Serialization;

namespace Level.World
{
    public class GoapWorldRegistry : MonoBehaviour
    {
        [SerializeField] private ThoughtDatabase _thoughtDatabase;
        [SerializeField] private EventDatabase _eventDatabase;
        private readonly List<BaseSmartObject> allObjects = new();

        // Group objects by type for fast queries
        private readonly Dictionary<string, List<BaseSmartObject>> objectsByType = new();
        
        //todo: move somewhere else and not global
        [SerializeField] public StringKey treeResourceKey;
        
        // For ReservationManager to query
        public List<BaseSmartObject> GetObjectsByType(string type)
        {
            return objectsByType.TryGetValue(type, out var list) ? list : new List<BaseSmartObject>();
        }

        public List<BaseSmartObject> GetAllObjects()
        {
            return allObjects;
        }

        // World data access
        public Dictionary<string, BlackboardInstance> GetWorldData()
        {
            return worldData?.GetAllValues();
        }

        public EBiomeType GetBiomeAtWorldPosition(Vector3 transformPosition)
        {
            return MapGeneration.Instance?.GetBiomeAtWorldPosition(transformPosition) ?? EBiomeType.OutOfBounds;
        }

        public bool IsInBounds(Vector3 worldPosition)
        {
            return MapGeneration.Instance?.IsInBounds(worldPosition) ?? false;
        }

        private BlackboardComponent worldData;
        public static GoapWorldRegistry Instance { get; private set; }
        
        #region Lifecyle

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }

            _thoughtDatabase.Initialise();
            ThoughtGenerator.Initialise(_thoughtDatabase);
        }

        private void Start()
        {
            worldData = GetComponent<BlackboardComponent>();

            if (worldData == null)
                Debug.LogError($"{nameof(GoapWorldRegistry)}: {nameof(BlackboardComponent)} is null");
        }

        #endregion
        
        public void RegisterSmartObject(BaseSmartObject smartObject)
        {
            if (smartObject == null) return;

            allObjects.Add(smartObject);

            var type = smartObject.ObjectType.name;
            if (!objectsByType.ContainsKey(type))
                objectsByType[type] = new List<BaseSmartObject>();

            objectsByType[type].Add(smartObject);
        }

        public void UnregisterSmartObject(BaseSmartObject smartObject)
        {
            if (smartObject == null) return;

            allObjects.Remove(smartObject);
            objectsByType[smartObject.ObjectType.name]?.Remove(smartObject);
        }

    }
}