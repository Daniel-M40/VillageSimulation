using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Event.Data
{
    [CreateAssetMenu(menuName = "Events/Database")]
    public class EventDatabase : ScriptableObject
    {
        [CanBeNull] [SerializeField] private AudioClip _eventSound;
        [CanBeNull] [SerializeField] private AudioClip _criticalEventSound;
        
        [CanBeNull] public AudioClip EventSound => _eventSound;
        [CanBeNull] public AudioClip CriticalEventSound => _criticalEventSound;
        
        public List<EventTemplate> templates;
        private Dictionary<string, EventTemplate> _cache;
    
        public void Initialise() => _cache = templates.ToDictionary(t => t.templateId);
    
        public EventTemplate GetTemplate(string id) => _cache.GetValueOrDefault(id);
    
        public EventTemplate GetRandomWeighted(EEventType type)
        {
            var pool = templates.Where(t => t.type == type).ToList();
            float total = pool.Sum(t => t.weight);
            float roll = Random.Range(0, total);
        
            float cumulative = 0f;
            foreach (var template in pool)
            {
                cumulative += template.weight;
                if (roll <= cumulative) return template;
            }
            return pool.Last();
        }
    
        public string GenerateMessage(GameEvent evt)
        {
            var template = _cache[evt.TemplateId];
            var msg = template.messageFormat;
        
            foreach (var kvp in evt.Context)
            {
                msg = msg.Replace($"{{{kvp.Key}}}", kvp.Value?.ToString() ?? "");
            }

            msg = msg.Replace("{", "");
            msg = msg.Replace("}", "");
            
            return msg;
        }
    }
    
}