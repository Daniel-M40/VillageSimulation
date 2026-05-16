using System.Collections.Generic;
using AI;
using Components.Blackboard.Stats;
using JetBrains.Annotations;
using UI_Toolkit.Analytics;
using UI_Toolkit.Components.Buttons.UI.Common.Components;
using UnityEngine.UIElements;

namespace UI_Toolkit.MainGame.Tabs
{
    /// <summary>
    ///     Handles the Stats tab display
    /// </summary>
    public class StatsTabUI
    {
        private enum EViewMode
        {
            ProgressBar,
            Chart
        }
        
        private readonly VisualElement _container;
        private readonly List<ProgressBarRow> _progressBars = new();
        private VillagerStatChart _chart;
        private readonly MenuButton _swapViewModeButton;

        [CanBeNull] private GoapAgent agent;

        private EViewMode ViewMode { get; set; } = EViewMode.ProgressBar;
        
        public StatsTabUI(VisualElement container, Button swapButton)
        {
            _container = container;
            _swapViewModeButton = new MenuButton(swapButton);

            _swapViewModeButton.OnClicked += () =>
            {
                switch (ViewMode)
                {
                    //swap view mode
                    case EViewMode.Chart:
                        _swapViewModeButton.ChangeLabel("Chart View");
                        ViewMode = EViewMode.ProgressBar;
                        break;
                    case EViewMode.ProgressBar:
                        _swapViewModeButton.ChangeLabel("Progress Bar View");
                        ViewMode = EViewMode.Chart;
                        break;
                }
                
                Initialise(agent);
            };
        }

        public void Initialise(GoapAgent agent)
        {
            if (agent == null) return;

            this.agent = agent;
            
            Clear();

            var statsComponent = agent.GetStatsComponent();
            if (statsComponent == null) return;

            _container.style.display = DisplayStyle.Flex;
            
            if (ViewMode == EViewMode.ProgressBar)
            {
                foreach (var pair in statsComponent.GetAllValues())
                {
                    var stat = pair.Value;

                    // Skip stats that shouldn't be displayed
                    if (!stat.ShowInUI()) continue;

                    var row = UIElementFactory.CreateProgressBarRow(stat.GetName());
                    _container.Add(row.Container);
                    _progressBars.Add(row);
                }
                
                _container.style.flexDirection = FlexDirection.Column;
            }
            else if (ViewMode == EViewMode.Chart)
            {
                _chart = new VillagerStatChart
                {
                    csvFile = agent.GetStatsComponent().LoggerFullPath
                };

                var chart = _chart.CreateVillagerStatChart();

                _container.style.flexDirection = FlexDirection.Row;
                
                _container.Add(chart);
                _container.Add(chart.RebuildLegend());
            }
        }


        public void Update(GoapAgent agent)
        {
            if (agent?.GetStatsComponent() == null) return;

            switch (ViewMode)
            {
                case EViewMode.ProgressBar:
                {
                    var statsComponent = agent.GetStatsComponent();
                
                    //update progress bars
                    foreach (var row in _progressBars) UpdateProgressBar(row, statsComponent);
                    break;
                }
                case EViewMode.Chart:
                    // update chart
                    _chart.UpdateVillagerChart();
                    break;
            }
        }

        private void UpdateProgressBar(ProgressBarRow row, StatsComponent statsComponent)
        {
            if (row.ProgressBar == null || statsComponent == null) return;

            var stat = statsComponent.Get(row.ProgressBar.name);
            if (stat == null) return;

            var normalized = stat.GetCurrentValueNormalised();
            var current = stat.GetCurrentValue();

            row.ProgressBar.value = normalized;
            row.ValueLabel.text = $"{current:F0}";

            UIElementFactory.UpdateProgressBarColor(row.ProgressBar, normalized);
        }

        private void Clear()
        {
            _container?.Clear();
            _progressBars.Clear();
        }
    }
}