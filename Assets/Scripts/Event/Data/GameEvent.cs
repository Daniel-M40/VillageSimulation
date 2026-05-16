using System.Collections.Generic;

namespace Event.Data
{
    public class GameEvent
    {
        public string TemplateId;
        public EEventType Type;
        public EEventPriority Priority;
        public float Timestamp;
        public Dictionary<string, object> Context = new();
        public bool Acknowledged;
    
        public string GetDisplayText(EventDatabase db) => db.GenerateMessage(this);
    }
}