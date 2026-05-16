using System.Collections.Generic;
using UnityEngine;

namespace Components.Traits
{
    [CreateAssetMenu(menuName = "AI/Trait/TraitConfiguration")]
    public class TraitConfiguration : ScriptableObject
    {
        [SerializeField] public List<TraitData> traitDataList;

        [Range(0f, 1f)] [Tooltip("Chance for each trait to be added.")] [SerializeField]
        public float chanceToAddTrait = 0.5f;

        [Tooltip("Maximum number of traits that can be added. Set 0 for unlimited.")] [SerializeField]
        public int maxTraits = 3;
    }
}