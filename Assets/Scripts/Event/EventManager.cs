using System;
using System.Collections.Generic;
using System.Linq;
using Audio;
using Event.Data;
using JetBrains.Annotations;
using UnityEngine;

namespace Event
{
    public class EventManager : MonoBehaviour
    {
        [SerializeField] private EventDatabase database;
        [SerializeField] private int maxHistory = 100;
        [SerializeField] private int recentInSeconds = 120;
        
        private List<GameEvent> _history = new();
        private Queue<GameEvent> _pending = new();
        private Dictionary<string, float> _templateCooldowns = new();
        private HashSet<string> _firedOnce = new();
        private float? _lastCriticalEventTime;

        private static EventManager _instance;
        public static EventManager Instance => _instance;
        
        public event Action<GameEvent> OnEventFired;
        public event Action OnCriticalEvent;
        public EventDatabase EventDatabase => database;

        public bool CriticalEventRecently => CriticalEventFiredHistory();
        
        private void Awake()
        {
            if (_instance == null)
            {
                _instance = this;
                DontDestroyOnLoad(gameObject);
                database?.Initialise();
            }
            else
            {
                Destroy(gameObject);
            }
        }
        
        public void Fire(EventBuilder builder)
        {
            var evt = builder.Build(database);
            var template = database.GetTemplate(evt.TemplateId);
            
            if (template.fireOnce && _firedOnce.Contains(evt.TemplateId)) return;
            
            if (template.cooldownSeconds > 0 && _templateCooldowns.TryGetValue(evt.TemplateId, out float last))
            {
                if (Time.time - last < template.cooldownSeconds) return;
            }
            
            _history.Add(evt);
            if (_history.Count > maxHistory) _history.RemoveAt(0);
            
            if (evt.Priority != EEventPriority.Minor) _pending.Enqueue(evt);
            
            _templateCooldowns[evt.TemplateId] = Time.time;
            if (template.fireOnce) _firedOnce.Add(evt.TemplateId);

            // use override sound otherwise use default sounds
            if (template.overrideSound)
            {
                AudioManager.Instance?.PlaySFX(template.overrideSound);
            }
            else
            {
                AudioManager.Instance?.PlaySFX(template.priority == EEventPriority.Critical
                    ? database.CriticalEventSound
                    : database.EventSound);
            }
            
            OnEventFired?.Invoke(evt);
            if (evt.Priority == EEventPriority.Critical)
            {
                _lastCriticalEventTime = Time.time;
                OnCriticalEvent?.Invoke();
            }
        }

        private IEnumerable<GameEvent> GetHistory(EEventType? filter = null, float sinceSec = 0)
        {
            return _history.Where(e => 
                (filter == null || e.Type == filter) && 
                (sinceSec == 0 || Time.time - e.Timestamp < sinceSec));
        }
        
        public void Acknowledge(GameEvent evt)
        {
            evt.Acknowledged = true;
            if (_pending.Contains(evt)) _pending = new Queue<GameEvent>(_pending.Where(e => e != evt));
        }

        public GameEvent GetNextPending()
        {
            return _pending.Peek();
        }

        private bool CriticalEventFiredHistory()
        {
            // List of event types to check
            var eventTypes = new[]
            {
                EEventType.World,
                EEventType.Village,
                EEventType.Villager,
                EEventType.Entity
            };

            return eventTypes.Select(type => GetHistory(type))
                .Any(history => history.Any(x => x.Priority == EEventPriority.Critical));
        }

        public float? GetLastCriticalEventTime() => _lastCriticalEventTime;

        public bool IsCriticalEventRecent(float windowSeconds)
        {
            if (!_lastCriticalEventTime.HasValue) return false;
            return Time.time - _lastCriticalEventTime.Value < windowSeconds;
        }

    }
}