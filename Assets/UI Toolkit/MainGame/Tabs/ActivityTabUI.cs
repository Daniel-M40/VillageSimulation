using AI;
using UnityEngine.UIElements;

namespace UI_Toolkit.MainGame.Tabs
{
    /// <summary>
    ///     Handles the Activity tab display
    /// </summary>
    public class ActivityTabUI
    {
        private readonly Label _currentActionLabel;
        private readonly Label _currentGoalLabel;
        private readonly Label _goalPriorityLabel;

        public ActivityTabUI(Label currentGoal, Label currentAction, Label goalPriority)
        {
            _currentGoalLabel = currentGoal;
            _currentActionLabel = currentAction;
            _goalPriorityLabel = goalPriority;
        }

        public void Initialise(GoapAgent agent)
        {
            // Activity tab doesn't need initialisation, only updates
        }

        public void Update(GoapAgent agent)
        {
            if (agent == null) return;

            UpdateGoalDisplay(agent);
            UpdateActionDisplay(agent);
        }

        private void UpdateGoalDisplay(GoapAgent agent)
        {
            if (_currentGoalLabel == null) return;

            if (agent.CurrentGoal != null)
            {
                _currentGoalLabel.text = agent.CurrentGoal.Name;

                if (_goalPriorityLabel != null && agent.Context != null)
                {
                    var utility = agent.CurrentGoal.Consideration.Evaluate(agent.Context);
                    _goalPriorityLabel.text = utility.ToString("F2");
                }
            }
            else
            {
                _currentGoalLabel.text = "None";
                if (_goalPriorityLabel != null)
                    _goalPriorityLabel.text = "-";
            }
        }

        private void UpdateActionDisplay(GoapAgent agent)
        {
            if (_currentActionLabel == null) return;

            if (agent.CurrentAction != null)
            {
                var status = agent.CurrentAction.Complete ? "Complete" : "Running";
                _currentActionLabel.text = $"{agent.CurrentAction.Name} ({status})";
            }
            else
            {
                _currentActionLabel.text = "None";
            }
        }
    }
}