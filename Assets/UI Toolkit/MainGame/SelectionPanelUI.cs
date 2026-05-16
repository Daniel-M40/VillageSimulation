using AI;
using UI_Toolkit.MainGame.Tabs;
using UnityEngine.UIElements;

namespace UI_Toolkit.MainGame
{
    /// <summary>
    ///     Handles the agent selection panel and all its tabs
    /// </summary>
    public class SelectionPanelUI
    {
        private readonly ActivityTabUI _activityTab;
        private readonly GoalUtilityTabUI _goalUtilityTab;
        private readonly PlanTabUI _planTab;
        private readonly Label _selectionName;
        private readonly VisualElement _selectionPanel;
        private readonly Label _selectionType;

        // Tab handlers
        private readonly StatsTabUI _statsTab;
        private readonly StatusEffectsTabUI _statusEffectsTab;
        private readonly ThoughtsTabUI _thoughtsTab;
        private readonly TraitsTabUI _traitsTab;
        private readonly RelationshipTabUI _relationshipStatsTab;

        private GoapAgent _currentAgent;

        public SelectionPanelUI(VisualElement root)
        {
            // Query header elements
            _selectionPanel = root.Q<VisualElement>("SelectionPanel");
            _selectionName = root.Q<Label>("SelectionName");
            _selectionType = root.Q<Label>("SelectionType");

            // Initialise tab handlers
            _statsTab = new StatsTabUI(
                root.Q<VisualElement>("StatsContainer"),
                root.Q<Button>("SwapViewMode")
                    );
            
            _traitsTab = new TraitsTabUI(root.Q<ScrollView>("TraitsContainer"));
            
            _activityTab = new ActivityTabUI(
                root.Q<Label>("CurrentGoal"),
                root.Q<Label>("CurrentAction"),
                root.Q<Label>("GoalPriority")
            );
            
            _planTab = new PlanTabUI(
                root.Q<ScrollView>("ActionPlanList"),
                root.Q<Label>("TotalCost")
            );
            
            _statusEffectsTab = new StatusEffectsTabUI(root.Q<ScrollView>("EffectsContainer"));
            _goalUtilityTab = new GoalUtilityTabUI(root.Q<VisualElement>("UtilityEvalContainer"));
            _thoughtsTab = new ThoughtsTabUI(root.Q<ScrollView>("ThoughtsContainer"));

            // Initialise tab handlers
            _relationshipStatsTab = new RelationshipTabUI(
                root.Q<VisualElement>("RelationshipStatsContainer")
            );
            
            ShowNoSelection();
        }

        public void SetAgent(GoapAgent agent)
        {
            _currentAgent = agent;

            if (agent != null)
                ShowAgentSelection();
            else
                ShowNoSelection();
        }

        public void UpdatePanel(GoapAgent agent)
        {
            if (agent == null) return;

            _statsTab.Update(agent);
            _traitsTab.Update(agent);
            _activityTab.Update(agent);
            _planTab.Update(agent);
            _statusEffectsTab.Update(agent);
            _goalUtilityTab.Update(agent);
            _thoughtsTab.Update(agent);
            _relationshipStatsTab.Update(agent);
        }

        private void ShowNoSelection()
        {
            if (_selectionName != null) _selectionName.text = "No Selection";
            if (_selectionType != null) _selectionType.text = "";

            if (_selectionPanel != null)
                _selectionPanel.style.display = DisplayStyle.None;
        }

        private void ShowAgentSelection()
        {
            if (_selectionName != null) _selectionName.text = _currentAgent.GetEntityName();
            if (_selectionType != null) _selectionType.text = _currentAgent.EntityType;

            if (_selectionPanel != null)
                _selectionPanel.style.display = DisplayStyle.Flex;

            // Initialise all tabs with agent data
            _statsTab.Initialise(_currentAgent);
            _traitsTab.Initialise(_currentAgent);
            _activityTab.Initialise(_currentAgent);
            _planTab.Initialise(_currentAgent);
            _statusEffectsTab.Initialise(_currentAgent);
            _goalUtilityTab.Initialise(_currentAgent);
            _thoughtsTab.Initialise(_currentAgent);
            _relationshipStatsTab.Initialise(_currentAgent);
        }
    }
}