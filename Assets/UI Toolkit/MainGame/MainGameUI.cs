using System;
using System.Collections.Generic;
using AI;
using CameraController;
using Entities;
using Entities.Villager;
using Event;
using Event.Data;
using Level;
using UI_Toolkit.Enum;
using UI_Toolkit.MainGame.Tabs;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI_Toolkit.MainGame
{
    public enum ETimeSpeed
    {
        PAUSE,
        PLAY,
        SPEED_TIMES_2,
        SPEED_TIMES_3
    }

    /// <summary>
    ///     Main game UI controller - delegates to specialized UI handlers
    /// </summary>
    public class MainGameUI : MonoBehaviour, IUnityUI
    {
        [SerializeField] private UIDocument uiDocument;
        [SerializeField] private TimeSystem timeSystem;
        [SerializeField] private Camera2DController camera2DController;
        [SerializeField] [Range(1, 50)] private float customSpeed = 50;

        private VisualElement _rootVisualElement;
        private GoapAgent _selectedAgent;
        private VillagerAI _villagerAI;
        private SelectionPanelUI _selectionPanelUI;

        // UI Handlers
        private TopBarUI _topBarUI;
        private UpdateScheduler _updateScheduler;
        
        private VisualElement _eventsPanel;
        private ScrollView  _eventsList;

        public event Action<EGameUIState> OnContinue;
        public event Action<EGameUIState> OnExit;
        public event Action<EGameUIState> OnPauseClick;

        #region Lifecycle

        private void Awake()
        {
            uiDocument = GetComponent<UIDocument>();
            _rootVisualElement = uiDocument.rootVisualElement;
        }

        private void Start()
        {
            InitialiseUIHandlers();
            RegisterCallbacks();

            if (!camera2DController)
            {
                Debug.LogError($"{nameof(MainGameUI)}: {nameof(Camera2DController)} is null");
                return;
            }

            camera2DController.OnClickNpc += OnAgentClicked;
            
            EventManager.Instance.OnEventFired += OnEventFired;
            EventManager.Instance.OnCriticalEvent += OnCriticalEvent;
        }

        private void OnEventFired(GameEvent evt)
        {
            //slow down time for any event
            _topBarUI.SetTimeScale(ETimeSpeed.PLAY, 0);
            
            // Handled by OnCriticalEvent
            if (evt.Priority == EEventPriority.Critical) return; 
    
            var item = CreateEventItem(evt);
            _eventsList.Insert(0, item);
    
            StartCoroutine(AutoDismiss(evt, item, 10f));
        }

        private void OnCriticalEvent()
        {
            //pause the game to show critical event
            _topBarUI.SetTimeScale(ETimeSpeed.PLAY, 1);
            
            var evt = EventManager.Instance.GetNextPending();
            
            var item = CreateEventItem(evt);
            _eventsList.Insert(0, item);
    
            StartCoroutine(AutoDismiss(evt, item, 10f));
        }

        private VisualElement CreateEventItem(GameEvent evt)
        {
            var item = new VisualElement();
            item.AddToClassList("event-item");
    
            var label = new Label(evt.GetDisplayText(EventManager.Instance.EventDatabase));
            var dismissBtn = new Button(() => DismissEvent(evt, item))
            {
                style =
                {
                    color = Color.white,
                    fontSize = 25
                },
                text = "X"
            };
    
            label.AddToClassList("event-label");
            dismissBtn.AddToClassList("btn-danger-sm");
            
            item.Add(label);
            item.Add(dismissBtn);
            return item;
        }

        private void DismissEvent(GameEvent evt, VisualElement item)
        {
            EventManager.Instance.Acknowledge(evt);
            _eventsList.Remove(item);
        }

        private IEnumerator<WaitForSeconds> AutoDismiss(GameEvent evt, VisualElement item, float delay)
        {
            yield return new WaitForSeconds(delay);
            //if (!evt.Acknowledged) DismissEvent(evt, item);
        }

        private void Update()
        {
            _topBarUI?.UpdateTimeDisplay();
            _updateScheduler?.Tick(Time.unscaledDeltaTime);
        }

        private void OnDestroy()
        {
            if (camera2DController) camera2DController.OnClickNpc -= OnAgentClicked;

            _updateScheduler?.Dispose();
        }

        #endregion
        
        #region Event Handlers

        private void OnAgentClicked(GoapAgent agent)
        {
            SelectAgent(agent);
            if (agent != null) Debug.Log($"Selected agent: {agent.GetEntityName()}");
        }

        #endregion

        #region Agent Selection

        private void SelectAgent(GoapAgent agent)
        {
            _selectedAgent = agent;
            _selectionPanelUI.SetAgent(agent);
        }

        #endregion

        #region Updates

        private void UpdateResourceCounters()
        {
            //we should have access to the villagers village ref to get the following
            
            if (_selectedAgent == null) return;
            
            _villagerAI = _selectedAgent.GetComponent<VillagerAI>();
            
            var currentPop = _villagerAI.GetVillage().Population;
            var woodStorage = _villagerAI.GetVillage().WoodStorage;
            var foodStorage = _villagerAI.GetVillage().FoodStorage;
            
            _topBarUI?.UpdatePopulation(currentPop);
            _topBarUI?.UpdateWoodStorage(woodStorage);
            _topBarUI?.UpdateFoodStorage(foodStorage);
        }

        #endregion
        
        #region Initialisation

        private void InitialiseUIHandlers()
        {
            _topBarUI = new TopBarUI(_rootVisualElement, timeSystem, customSpeed);
            _topBarUI.OnPauseMenuClicked += () => OnPauseClick?.Invoke(EGameUIState.PauseMenu);

            _selectionPanelUI = new SelectionPanelUI(_rootVisualElement);

            _updateScheduler = new UpdateScheduler();
            _updateScheduler.Schedule("resources", 1f, UpdateResourceCounters);
            _updateScheduler.Schedule("selection", 0.5f, () => _selectionPanelUI.UpdatePanel(_selectedAgent));

            _eventsList = _rootVisualElement.Q<ScrollView>("EventsList");
        }

        private void RegisterCallbacks()
        {
            // Callbacks are registered within UI handlers
        }

        #endregion

        #region Public API

        public void ContinueBtnClicked()
        {
            OnContinue?.Invoke(EGameUIState.MainGame);
        }

        public void ExitBtnClicked()
        {
            OnExit?.Invoke(EGameUIState.MainMenu);
        }

        public void Show()
        {
            _rootVisualElement.style.display = DisplayStyle.Flex;
        }

        public void Hide()
        {
            _rootVisualElement.style.display = DisplayStyle.None;
        }

        #endregion
    }
}