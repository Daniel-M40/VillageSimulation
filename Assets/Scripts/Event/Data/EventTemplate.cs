using UnityEngine;

namespace Event.Data
{
    [System.Serializable]
    public class EventTemplate
    {
        public string templateId;
        public EEventType type;
        public EEventPriority priority;
        public string messageFormat; // "A {cause} killed {villagerName}"
        public float weight = 1f;
        public float cooldownSeconds = 0f;
        public AudioClip overrideSound;
        public bool fireOnce = false;
    }
}