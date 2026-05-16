using UnityEngine;

namespace Components.Relationship
{
    [System.Serializable]
    public class RelationshipEffectTrigger
    {
        [Tooltip("Change to performer's opinion of target")]
        [Range(-100, 100)]
        public float opinionDelta;
    
        [Tooltip("Change to performer's familiarity with target")]
        [Range(-100, 100)]
        public float familiarityDelta;
    }
}