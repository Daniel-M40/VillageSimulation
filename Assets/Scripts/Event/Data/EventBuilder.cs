using System.Collections.Generic;
using UnityEngine;

namespace Event.Data
{
    public class EventBuilder
    {
        private string _templateId;
        private Dictionary<string, object> _context = new();
    
        public EventBuilder Template(string id) { _templateId = id; return this; }
        public EventBuilder With(string key, object val) { _context[key] = val; return this; }
    
        public GameEvent Build(EventDatabase db)
        {
            var template = db.GetTemplate(_templateId);
            return new GameEvent 
            { 
                TemplateId = _templateId,
                Type = template.type,
                Priority = template.priority,
                Timestamp = Time.time,
                Context = _context
            };
        }
    }
}