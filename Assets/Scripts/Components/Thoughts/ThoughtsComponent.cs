using System;
using System.Collections.Generic;
using System.Linq;
using AI.Data;
using Components.Thoughts.Data;
using JetBrains.Annotations;
using Logger;
using UnityEngine;

namespace Components.Thoughts
{
    public class ThoughtsComponent : MonoBehaviour
    {
        [Tooltip("How many recent thoughts we can have")] [SerializeField]
        private int maxRecentThoughts = 20;

        [Tooltip("How long the thoughts last for")] [SerializeField]
        private float thoughtExpirySeconds = 300f;

        private readonly List<Thought> _longTermMemories = new();

        private readonly Queue<Thought> _recentThoughts = new();

        //keep track of the last thought and the key
        private Thought _lastThought;
        private StringKey _lastThoughtKey;
        
        #region Logging

        private CsvLogger _logger;
        [CanBeNull] private CountdownTimer _logTimer;

        [Header("Logging")]
        [SerializeField] public bool logToFile;
        [SerializeField] public float logInterval = 5;

        #endregion
        
        
        #region Lifecycle

        private void Awake()
        {
            if (!logToFile) return;
            
            // Build header from all data definitions
            var headers = new List<string> { "Time", "Message",  "Type", "Timestamp", "ActionKey" };
                
            _logger = new CsvLogger($"Thoughts", $"{gameObject.name}/{gameObject.GetInstanceID()}");
            
            //write the headers to the array
            _logger.WriteHeader(headers.ToArray());
                
            _logTimer = new CountdownTimer(logInterval);
                
            _logTimer.OnTimerStop += () =>
            {
                //default time value
                var row = new List<object> { Time.time };

                foreach (var thought in _recentThoughts)
                {
                    if (thought == null) return;

                    var message = thought.Message;

                    row.Add(message);
                    row.Add(thought.Type);
                    row.Add(thought.Timestamp);
                    row.Add(thought.ActionKey);
                }

                //write row to the file
                _logger.WriteRow(row.ToArray());

                _logTimer.Start();
            };

            _logTimer.Start();
        }

        private void Update()
        {
            _logTimer?.Tick(Time.deltaTime);
        }

        #endregion
        
        private void AddThought(StringKey key, string message, ThoughtType type, bool longTerm = false)
        {
            var thought = new Thought(message, type, key, longTerm);

            //if we have had the same thought within 2 seconds dont read it
            //prevents spam
            if (_lastThoughtKey == key && Time.time - _lastThought.Timestamp < 2f)
                return;

            _lastThought = thought;

            //add to long term or recent memories
            if (longTerm)
            {
                _longTermMemories.Add(thought);
            }
            else
            {
                _recentThoughts.Enqueue(thought);
                if (_recentThoughts.Count > maxRecentThoughts)
                    _recentThoughts.Dequeue();
            }
        }

        public void AddThought(ThoughtBuilder builder)
        {
            var thought = builder.Build();
            AddThought(thought.ActionKey, thought.Message, thought.Type, thought.IsLongTerm);
        }

        public IEnumerable<Thought> GetRecentThoughts()
        {
            return _recentThoughts.Where(t => Time.time - t.Timestamp < thoughtExpirySeconds);
        }

        public IEnumerable<Thought> GetLongTermMemories()
        {
            return _longTermMemories;
        }
    }
}