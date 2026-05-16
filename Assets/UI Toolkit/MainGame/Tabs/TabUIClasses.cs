using System;
using System.Collections.Generic;
using System.Linq;
using AI;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI_Toolkit.MainGame.Tabs
{
    /// <summary>
    ///     Handles the Traits tab display
    /// </summary>
    public class TraitsTabUI
    {
        private readonly ScrollView _container;

        public TraitsTabUI(ScrollView container)
        {
            _container = container;
        }

        public void Initialise(GoapAgent agent)
        {
            // Traits tab doesn't need initialisation, only updates
        }

        public void Update(GoapAgent agent)
        {
            if (_container == null) return;

            _container.Clear();

            var traits = agent?.GetTraitComponent()?.GetAllTraits()?.ToList();

            if (traits == null || traits.Count == 0)
            {
                _container.Add(UIElementFactory.CreateEmptyLabel("No traits found"));
                return;
            }

            foreach (var trait in traits)
            {
                var item = UIElementFactory.CreateSimpleListItem(trait.name);
                _container.Add(item);
            }
        }
    }

    /// <summary>
    ///     Handles the Status Effects tab display
    /// </summary>
    public class StatusEffectsTabUI
    {
        private readonly ScrollView _container;

        public StatusEffectsTabUI(ScrollView container)
        {
            _container = container;
        }

        public void Initialise(GoapAgent agent)
        {
            // Status effects tab doesn't need initialisation, only updates
        }

        public void Update(GoapAgent agent)
        {
            if (_container == null) return;

            _container.Clear();

            var activeEffects = agent?.GetStatsComponent()?.GetActiveEffects();

            if (activeEffects == null || activeEffects.Count == 0)
            {
                _container.Add(UIElementFactory.CreateEmptyLabel("No active status effects"));
                return;
            }

            foreach (var effectPair in activeEffects)
            {
                var item = UIElementFactory.CreateSimpleListItem(effectPair.Key);
                _container.Add(item);
            }
        }
    }

    /// <summary>
    ///     Handles the Goal Utility tab display
    /// </summary>
    public class GoalUtilityTabUI
    {
        private readonly VisualElement _container;
        private readonly List<ProgressBarRow> _progressBars = new();

        public GoalUtilityTabUI(VisualElement container)
        {
            _container = container;
        }

        public void Initialise(GoapAgent agent)
        {
            if (agent == null) return;

            Clear();

            var goals = agent.GetAllGoals();
            if (goals == null) return;

            foreach (var goal in goals)
            {
                var row = UIElementFactory.CreateProgressBarRow(goal.Name);
                _container.Add(row.Container);
                _progressBars.Add(row);
            }
        }

        public void Update(GoapAgent agent)
        {
            if (agent == null) return;

            var goals = agent.GetAllGoals();
            if (goals == null || goals.Count == 0) return;

            foreach (var row in _progressBars) UpdateUtilityBar(row, goals, agent);
        }

        private void UpdateUtilityBar(ProgressBarRow row, HashSet<AgentGoal> goals, GoapAgent agent)
        {
            if (row.ProgressBar == null || goals == null) return;

            var goal = goals.FirstOrDefault(g => g.Name == row.ProgressBar.name);
            if (goal == null) return;

            var utility = goal.Consideration.Evaluate(agent.Context);
            var percentage = utility * 100;

            row.ProgressBar.value = utility;
            row.ValueLabel.text = $"{percentage:F0}";

            UIElementFactory.UpdateProgressBarColor(row.ProgressBar, utility);
        }

        private void Clear()
        {
            _container?.Clear();
            _progressBars.Clear();
        }
    }

    /// <summary>
    ///     Handles the Thoughts tab display
    /// </summary>
    public class ThoughtsTabUI
    {
        private readonly ScrollView _container;

        public ThoughtsTabUI(ScrollView container)
        {
            _container = container;
        }

        public void Initialise(GoapAgent agent)
        {
            // Thoughts tab doesn't need initialisation, only updates
        }

        public void Update(GoapAgent agent)
        {
            if (_container == null) return;

            _container.Clear();

            var thoughts = agent?.GetThoughtsComponent()?.GetRecentThoughts()?.ToList();

            if (thoughts == null || thoughts.Count == 0)
            {
                _container.Add(UIElementFactory.CreateEmptyLabel("No current thoughts"));
                return;
            }

            // Sort by timestamp, most recent first
            foreach (var thought in thoughts.OrderByDescending(t => t.Timestamp))
            {
                var timeAgo = FormatTimeSpan(Time.time - thought.Timestamp);
                var item = UIElementFactory.CreateTimestampedItem(timeAgo, thought.Message);
                _container.Add(item);
            }
        }

        private string FormatTimeSpan(float seconds)
        {
            var timeSpan = TimeSpan.FromSeconds(seconds);
            return timeSpan.ToString(@"mm\:ss");
        }
    }
}