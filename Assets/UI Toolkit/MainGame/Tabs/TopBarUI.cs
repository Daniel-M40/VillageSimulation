using System;
using Level;
using UI_Toolkit.Components.Buttons.UI.Common.Components;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI_Toolkit.MainGame.Tabs
{
    /// <summary>
    ///     Handles the top bar UI including time controls, population, and menu
    /// </summary>
    public class TopBarUI
    {
        private const string BTN_ACTIVE_CLASS = "btn-active";
        private readonly float _customSpeed;
        private readonly MenuButton _fastButton;
        private readonly MenuButton _fasterButton;
        private readonly MenuButton _pauseButton;
        private readonly MenuButton _pauseMenuButton;
        private readonly MenuButton _playButton;

        // UI Elements
        private readonly Label _populationLabel;
        private readonly Label _woodResourceLabel;
        private readonly Label _foodResourceLabel;
        private readonly Label _timeLabel;

        private readonly TimeSystem _timeSystem;

        private ETimeSpeed _currentTimeSpeed = ETimeSpeed.PLAY;

        public TopBarUI(VisualElement root, TimeSystem timeSystem, float customSpeed)
        {
            _timeSystem = timeSystem;
            _customSpeed = customSpeed;

            // Query elements
            _populationLabel = root.Q<Label>("Population");
            _woodResourceLabel = root.Q<Label>("WoodResource");
            _foodResourceLabel = root.Q<Label>("FoodResource");
            _timeLabel = root.Q<Label>("Time");
            _pauseButton = new MenuButton(root.Q<Button>("Pause"));
            _playButton = new MenuButton(root.Q<Button>("Play"));
            _fastButton = new MenuButton(root.Q<Button>("Fast"));
            _fasterButton = new MenuButton(root.Q<Button>("Faster"));
            _pauseMenuButton = new MenuButton(root.Q<Button>("PauseMenuButton"));

            RegisterCallbacks();
            InitialiseDisplay();
        }

        public event Action OnPauseMenuClicked;

        private void RegisterCallbacks()
        {
            _pauseButton.OnClicked += () => SetTimeScale(ETimeSpeed.PAUSE, 0f);
            _playButton.OnClicked += () => SetTimeScale(ETimeSpeed.PLAY, 1f);
            _fastButton.OnClicked += () => SetTimeScale(ETimeSpeed.SPEED_TIMES_2, 2f);
            _fasterButton.OnClicked += () => SetTimeScale(ETimeSpeed.SPEED_TIMES_3, _customSpeed);
            _pauseMenuButton.OnClicked += () => OnPauseMenuClicked?.Invoke();
        }

        private void InitialiseDisplay()
        {
            if (_populationLabel != null)
                _populationLabel.text = "0";

            UpdateTimeButtonStates();
        }

        public void SetTimeScale(ETimeSpeed state, float scale)
        {
            _currentTimeSpeed = state;
            Time.timeScale = scale;

            // Disable debug logging at highest speed
            Debug.unityLogger.logEnabled = state != ETimeSpeed.SPEED_TIMES_3;

            UpdateTimeButtonStates();
        }

        private void UpdateTimeButtonStates()
        {
            // Clear all active states
            _pauseButton.RemoveFromClassList(BTN_ACTIVE_CLASS);
            _playButton.RemoveFromClassList(BTN_ACTIVE_CLASS);
            _fastButton.RemoveFromClassList(BTN_ACTIVE_CLASS);
            _fasterButton.RemoveFromClassList(BTN_ACTIVE_CLASS);

            // Set active state based on current speed
            var activeButton = _currentTimeSpeed switch
            {
                ETimeSpeed.PAUSE => _pauseButton,
                ETimeSpeed.PLAY => _playButton,
                ETimeSpeed.SPEED_TIMES_2 => _fastButton,
                ETimeSpeed.SPEED_TIMES_3 => _fasterButton,
                _ => null
            };

            activeButton?.AddToClassList(BTN_ACTIVE_CLASS);
        }
        
        public void UpdatePopulation(int population)
        {
            if (_populationLabel != null)
                _populationLabel.text = population.ToString();
        }
        
        public void UpdateWoodStorage(int woodStorage)
        {
            if (_woodResourceLabel != null)
                _woodResourceLabel.text = woodStorage.ToString();
        }
        
        public void UpdateFoodStorage(int foodStorage)
        {
            if (_foodResourceLabel != null)
                _foodResourceLabel.text = foodStorage.ToString();
        }

        public void UpdateTimeDisplay()
        {
            if (_timeSystem && _timeLabel != null) _timeLabel.text = _timeSystem.GetFormattedDate();
        }
    }
}