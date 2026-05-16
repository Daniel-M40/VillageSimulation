using System;
using Components.Blackboard;
using JetBrains.Annotations;
using Level.World;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

namespace Level
{
    public class TimeSystem : MonoBehaviour
    {
        [SerializeField] private float timeSpeed = 10f;

        [SerializeField] private Color targetDayTimeColour;
        [SerializeField] private Color targetNightTimeColour;
        
        private Light2D _light2D;
        private Color _range;
        private BlackboardComponent _worldData;
        public float CurrentTime { get; private set; }
        public int CurrentDay { get; private set; } = 1;
        public int CurrentMonth { get; private set; } = 1;
        public int CurrentYear { get; private set; } = 1;
        public float CurrentHour { get; private set; }
        
#if UNITY_EDITOR
        [Header("Experiment (Editor Only)")]
        [SerializeField] private ExperimentConfig experimentConfig;
        private int _daysElapsed;
        
        [SerializeField] private SceneField mainMenuScene;
#endif
        
        /// <summary>
        ///     Singleton
        /// </summary>
        [CanBeNull]
        public static TimeSystem Instance { get; private set; }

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
            _worldData = GetComponent<BlackboardComponent>();
            _light2D = GetComponent<Light2D>();

            CurrentYear = Random.Range(0, DateTime.Now.Year);

            CurrentDay = GameConfigManager.Instance?.GetGameConfig()?.currentDay ?? 1;
            CurrentMonth = GameConfigManager.Instance?.GetGameConfig()?.currentMonth ?? 1;
            CurrentYear = GameConfigManager.Instance?.GetGameConfig()?.currentYear ?? 1;
        }

        private void Update()
        {
            if (_light2D == null) return;

            var t = 1f - Mathf.Abs(CurrentTime) / 100f;
            _light2D.color = Color.Lerp(targetNightTimeColour, targetDayTimeColour, t);
        }

        private void FixedUpdate()
        {
            if (!_worldData) return;

            var timeOfDay = _worldData.Get("TimeOfDay");
            if (timeOfDay == null) return;

            timeOfDay.Decrease(timeSpeed * Time.fixedDeltaTime);
            CurrentTime = timeOfDay.currentValue;

            CurrentHour = (100f - CurrentTime) * 0.12f % 24f;
            if (CurrentHour < 0) CurrentHour += 24f;

            _worldData.Modify("CurrentHour", CurrentHour);
            
            if (!(CurrentTime <= timeOfDay.minValue)) return;
            
            AdvanceDay();
            timeOfDay.SetValue(timeOfDay.maxValue);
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
        
        private void AdvanceDay()
        {
            CurrentDay++;

            if (CurrentDay > 31)
            {
                CurrentDay = 0;
                CurrentMonth++;

                if (CurrentMonth > 12)
                {
                    CurrentMonth = 0;
                    CurrentYear++;
                }
            }

            var manager = GameConfigManager.Instance;
            if (!manager || manager.GetGameConfig() == null) return;

            manager.GetGameConfig().currentDay = CurrentDay;
            manager.GetGameConfig().currentMonth = CurrentMonth;
            manager.GetGameConfig().currentYear = CurrentYear;
            
#if UNITY_EDITOR
            _daysElapsed++;
            if (experimentConfig != null 
                && experimentConfig.simulationDays > 0 
                && _daysElapsed >= experimentConfig.simulationDays)
            {
                Debug.Log($"[Experiment] Simulation paused after {_daysElapsed} in-game days.");
                SceneManager.LoadScene(mainMenuScene);
            }
#endif
        }

        private string GetFormattedTime()
        {
            var hours = CurrentHour;

            var h = Mathf.FloorToInt(hours);
            var m = Mathf.FloorToInt((hours - h) * 60f);
            return $"{h:00}:{m:00}";
        }

        public string GetFormattedDate()
        {
            var time = GetFormattedTime();

            return $"{CurrentDay}/{CurrentMonth}/{CurrentYear}: {time}";
        }

        /// <summary>
        /// Returns true if the current time is during night hours (22:00 - 06:00)
        /// </summary>
        public bool IsNightTime() => CurrentHour >= 22 || CurrentHour < 6;

        /// <summary>
        /// Returns true if the current time is during day hours (06:00 - 22:00)
        /// </summary>
        public bool IsDayTime() => CurrentHour >= 6 && CurrentHour < 22;

        #endregion
    }
}