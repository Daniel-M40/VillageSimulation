using System.Linq;
using AI;
using UnityEngine.UIElements;

namespace UI_Toolkit.MainGame.Tabs
{
    /// <summary>
    ///     Handles the Plan tab display showing the agent's action plan
    /// </summary>
    public class PlanTabUI
    {
        private readonly ScrollView _actionPlanList;
        private readonly Label _totalCostLabel;

        public PlanTabUI(ScrollView actionPlanList, Label totalCostLabel)
        {
            _actionPlanList = actionPlanList;
            _totalCostLabel = totalCostLabel;
        }

        public void Initialise(GoapAgent agent)
        {
            // Plan tab doesn't need initialisation, only updates
        }

        public void Update(GoapAgent agent)
        {
            if (_actionPlanList == null) return;

            _actionPlanList.Clear();

            if (agent?.ActionPlan == null || agent.ActionPlan.Actions.Count == 0)
            {
                ShowEmptyState();
                return;
            }

            BuildPlanList(agent);
            UpdateTotalCost(agent.ActionPlan.TotalCost);
        }

        private void ShowEmptyState()
        {
            var emptyLabel = UIElementFactory.CreateEmptyLabel("No active plan");
            _actionPlanList.Add(emptyLabel);

            if (_totalCostLabel != null)
                _totalCostLabel.text = "Total Cost: 0.0";
        }

        private void BuildPlanList(GoapAgent agent)
        {
            var index = 1;

            // Reverse the plan to show in execution order
            foreach (var action in agent.ActionPlan.Actions.Reverse())
            {
                var isCurrent = action == agent.CurrentAction;
                var planItem = UIElementFactory.CreatePlanItem(
                    index,
                    action.Name,
                    action.Priority,
                    isCurrent
                );

                _actionPlanList.Add(planItem);
                index++;
            }
        }

        private void UpdateTotalCost(float totalCost)
        {
            if (_totalCostLabel != null) _totalCostLabel.text = $"Total Cost: {totalCost:F1}";
        }
    }
}