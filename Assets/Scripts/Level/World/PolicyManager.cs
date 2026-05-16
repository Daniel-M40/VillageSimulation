using System.Collections.Generic;
using UnityEngine;

namespace Level.World
{
using System;
using Components.Blackboard;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using Random = UnityEngine.Random;

namespace Level
{
    public enum EGoalCategory
    {
        Work,
        Rest,
        Leisure,
        Survival,  // eating, healing — always acceptable
        Social
    }
    
    [Serializable]
    public class ScheduleBlock
    {
        public float startHour;   // 0-24
        public float endHour;     // 0-24
        public EGoalCategory expectedCategory;
    }
    
    public class PolicyManager : MonoBehaviour
    {
        /// <summary>
        ///     Singleton
        /// </summary>
        [CanBeNull]
        public static PolicyManager Instance { get; private set; }

        [Header("Work Policy")]
        public List<ScheduleBlock> schedule = new()
        {
            new ScheduleBlock { startHour = 6,  endHour = 18, expectedCategory = EGoalCategory.Work },
            new ScheduleBlock { startHour = 18, endHour = 21, expectedCategory = EGoalCategory.Leisure },
            new ScheduleBlock { startHour = 21, endHour = 6,  expectedCategory = EGoalCategory.Rest }
        };

        [Header("Social Observation")]
        [SerializeField] private SocialObservationConfig observationConfig;

        public SocialObservationConfig ObservationConfig => observationConfig;
        
        #region Lifecycle
        
        private void Awake()
        {
            Instance = Instance ?? this;
            if (Instance != this)
            {
                DestroyImmediate(gameObject);
                return;
            }
        }

        private void Start()
        {
            
        }
        
        /// <summary>
        ///     Clear out the pseudo-singleton
        /// </summary>
        private void OnDestroy()
        {
            Instance = Instance == this ? null : Instance;
        }

        #endregion

        #region Actions
        
        public EGoalCategory GetExpectedCategory(float currentHour)
        {
            foreach (var block in schedule)
            {
                if (block.startHour > block.endHour)
                {
                    if (currentHour >= block.startHour || currentHour < block.endHour)
                        return block.expectedCategory;
                }
                else
                {
                    if (currentHour >= block.startHour && currentHour < block.endHour)
                        return block.expectedCategory;
                }
            }
            
            return EGoalCategory.Leisure; // fallback
        }
        
        #endregion
    }
}
}