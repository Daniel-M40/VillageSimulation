using UnityEngine;

namespace Components.Blackboard
{
    [CreateAssetMenu(menuName = "UtilityAI/BlackboardData")]
    public class BlackboardDataSO : ScriptableObject
    {
        public new string name;
        public float defaultValue = 100f;
        public int minValue;
        public int maxValue = 100;
        public bool debugLog;
    }
}