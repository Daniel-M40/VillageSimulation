using System;
using System.Collections.Generic;
using System.Linq;
using Components.Blackboard.Stats;
using Logger;
using UnityEngine;

namespace Components.Blackboard
{
    /// <summary>
    ///     Base component for managing named float values in a blackboard pattern.
    ///     Provides storage, lookup, modification, and events when values reach zero.
    /// </summary>
    public class BlackboardBase<T> : MonoBehaviour where T : BlackboardInstance
    {
        [SerializeField] protected List<BlackboardDataSO> dataDefinitions;

        //logging config
        [SerializeField] public bool logToFile;
        [SerializeField] public float logInterval = 5;

        protected CsvLogger _logger;
        private CountdownTimer _logTimer;

        protected Dictionary<string, T> values = new();

        /// <summary>
        ///     Get the number of entries in the blackboard.
        /// </summary>
        public int Count => values.Count;

        public string LoggerFullPath => _logger.FullPath;
        
        protected virtual void Awake()
        {
            if (dataDefinitions == null || dataDefinitions.Count == 0)
            {
                Debug.LogWarning($"[{gameObject.name}] BlackboardComponent has no data definitions!");
                return;
            }

            if (logToFile)
            {
                _logger = new CsvLogger($"BlackBoardBase", $"{gameObject.name}/{gameObject.GetInstanceID()}");

                _logTimer = new CountdownTimer(logInterval);

                _logTimer.OnTimerStop += () =>
                {
                    LogStats();
                    _logTimer.Start();
                };

                _logTimer.Start();
            }

            InitialiseValues();
        }

        private void Update()
        {
            if (logToFile) _logTimer.Tick(Time.deltaTime);
        }


        private void OnDestroy()
        {
            _logger?.Dispose();
        }

        public event Action<string> OnValueEmpty;

        protected virtual void InitialiseValues()
        {
            // Build header from all data definitions
            var headers = new List<string> { "time" };

            foreach (var def in dataDefinitions)
            {
                if (def == null) continue;

                try
                {
                    T instance;

                    if (def is StatDataSO so)
                        instance = new StatInstance(so) as T;
                    else
                        instance = new BlackboardInstance(def) as T;

                    values[def.name] = instance;

                    if (logToFile)
                        //create header in csv file
                        headers.Add(def.name);
                }
                catch (Exception ex)
                {
                    Debug.LogException(ex);

                    throw;
                }
            }

            if (logToFile)
                //write the headers to the array
                _logger.WriteHeader(headers.ToArray());
        }

        private void LogStats()
        {
            //default time value
            var row = new List<object> { Time.time };

            //add the rest of the key value pairs
            row.AddRange(values.Select(kvp => kvp.Value.currentValue).Cast<object>());

            //write row to the file
            _logger.WriteRow(row.ToArray());
        }

        /// <summary>
        ///     Get the current value for a given key.
        /// </summary>
        public virtual BlackboardInstance Get(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                Debug.LogError("Key is empty");
                return null;
            }

            try
            {
                if (values.TryGetValue(key, out var blackboardInstance))
                    return blackboardInstance;

                Debug.LogWarning($"[{gameObject.name}] Key '{key}' not found in Blackboard!");
            }
            catch (ArgumentException argEx)
            {
                Debug.LogError($"[{gameObject.name}] Key '{key}' not found in Blackboard!. Exception: {argEx}");
            }

            return null;
        }

        /// <summary>
        ///     Set a value directly, clamped to min/max bounds.
        /// </summary>
        private void Set(BlackboardInstance instance, float value)
        {
            instance.SetValue(value);

            // Fire event if value just the min value
            if (instance.currentValue <= instance.minValue) OnValueEmpty?.Invoke(instance.GetName());
        }

        /// <summary>
        ///     Modify a value by a delta amount.
        /// </summary>
        public void Modify(string key, float delta)
        {
            if (values.TryGetValue(key, out var blackboardInstance))
            {
                Set(blackboardInstance, blackboardInstance.currentValue + delta);
            }
            else
                Debug.LogWarning($"[{gameObject.name}] Key '{key}' not found in Blackboard!");
        }

        public virtual Dictionary<string, T> GetAllValues()
        {
            return values;
        }

        /// <summary>
        ///     Check if a key exists in the blackboard.
        /// </summary>
        public bool HasKey(string key)
        {
            return values.ContainsKey(key);
        }
    }
}