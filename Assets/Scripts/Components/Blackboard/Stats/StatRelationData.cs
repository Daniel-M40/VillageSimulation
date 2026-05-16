using System.Collections.Generic;
using Components.Blackboard.Stats;
using Enum;
using UnityEngine;

namespace Components.Stats
{
    [CreateAssetMenu(menuName = "UtilityAI/Stat Relation", order = 0)]
    public class StatRelationData : ScriptableObject
    {
        public StatDataSO stat;
        public List<StatDataSO> affects;
        public int amount;
        public EModification modification;
    }
}