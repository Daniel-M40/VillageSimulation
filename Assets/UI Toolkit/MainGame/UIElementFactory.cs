using UnityEngine.UIElements;

namespace UI_Toolkit.MainGame
{
    /// <summary>
    ///     Factory for creating common UI elements with consistent styling
    /// </summary>
    public static class UIElementFactory
    {
        // CSS Classes
        private const string STAT_ROW_CLASS = "stat-row";
        private const string STAT_NAME_CLASS = "stat-name";
        private const string STAT_VALUE_CLASS = "stat-value";
        private const string STAT_BAR_CLASS = "stat-bar";
        private const string PLAN_ITEM_CLASS = "plan-item";
        private const string PLAN_NUMBER_CLASS = "plan-number";
        private const string PLAN_ACTION_CLASS = "plan-action";
        private const string PLAN_COST_CLASS = "plan-cost";
        private const string PLAN_CURRENT_CLASS = "plan-current";
        private const string ACTIVITY_VALUE_CLASS = "activity-value";

        // Color classes for progress bars
        private const string FULL_BAR_CLASS = "full-bar";
        private const string MEDIUM_BAR_CLASS = "medium-bar";
        private const string LOW_BAR_CLASS = "low-bar";

        /// <summary>
        ///     Creates a progress bar row with label, bar, and value display
        /// </summary>
        public static ProgressBarRow CreateProgressBarRow(string name)
        {
            var container = new VisualElement();
            container.AddToClassList(STAT_ROW_CLASS);

            var nameLabel = new Label(name);
            nameLabel.AddToClassList(STAT_NAME_CLASS);

            var progressBar = new ProgressBar
            {
                name = name,
                lowValue = 0,
                highValue = 1
            };
            progressBar.AddToClassList(FULL_BAR_CLASS);
            progressBar.AddToClassList(STAT_BAR_CLASS);

            var valueLabel = new Label("0");
            valueLabel.AddToClassList(STAT_VALUE_CLASS);

            container.Add(nameLabel);
            container.Add(progressBar);
            container.Add(valueLabel);

            return new ProgressBarRow
            {
                Container = container,
                NameLabel = nameLabel,
                ProgressBar = progressBar,
                ValueLabel = valueLabel
            };
        }

        /// <summary>
        ///     Creates a simple list item with text
        /// </summary>
        public static VisualElement CreateSimpleListItem(string text, string additionalClass = null)
        {
            var item = new VisualElement();
            item.AddToClassList(PLAN_ITEM_CLASS);

            if (!string.IsNullOrEmpty(additionalClass)) item.AddToClassList(additionalClass);

            var label = new Label(text);
            label.AddToClassList(PLAN_ACTION_CLASS);

            item.Add(label);

            return item;
        }

        /// <summary>
        ///     Creates a numbered plan item
        /// </summary>
        public static VisualElement CreatePlanItem(int number, string actionName, float priority,
            bool isCurrent = false)
        {
            var item = new VisualElement();
            item.AddToClassList(PLAN_ITEM_CLASS);

            if (isCurrent) item.AddToClassList(PLAN_CURRENT_CLASS);

            var numberLabel = new Label(number.ToString());
            numberLabel.AddToClassList(PLAN_NUMBER_CLASS);

            var actionLabel = new Label(actionName);
            actionLabel.AddToClassList(PLAN_ACTION_CLASS);

            var priorityLabel = new Label($"Priority: {priority:F1}");
            priorityLabel.AddToClassList(PLAN_COST_CLASS);

            item.Add(numberLabel);
            item.Add(actionLabel);
            item.Add(priorityLabel);

            return item;
        }

        /// <summary>
        ///     Creates a timestamped item (for thoughts)
        /// </summary>
        public static VisualElement CreateTimestampedItem(string timestamp, string message)
        {
            var item = new VisualElement();
            item.AddToClassList(PLAN_ITEM_CLASS);

            var timeLabel = new Label(timestamp);
            timeLabel.AddToClassList(PLAN_NUMBER_CLASS);

            var messageLabel = new Label(message);
            messageLabel.AddToClassList(PLAN_ACTION_CLASS);

            item.Add(timeLabel);
            item.Add(messageLabel);

            return item;
        }

        /// <summary>
        ///     Creates an empty state label
        /// </summary>
        public static Label CreateEmptyLabel(string text)
        {
            var label = new Label(text);
            label.AddToClassList(ACTIVITY_VALUE_CLASS);
            return label;
        }

        /// <summary>
        ///     Updates progress bar color based on normalized value
        /// </summary>
        public static void UpdateProgressBarColor(ProgressBar bar, float normalizedValue)
        {
            // Remove all color classes
            bar.RemoveFromClassList(FULL_BAR_CLASS);
            bar.RemoveFromClassList(MEDIUM_BAR_CLASS);
            bar.RemoveFromClassList(LOW_BAR_CLASS);

            // Add appropriate class
            if (normalizedValue > 0.6f)
                bar.AddToClassList(FULL_BAR_CLASS);
            else if (normalizedValue > 0.3f)
                bar.AddToClassList(MEDIUM_BAR_CLASS);
            else
                bar.AddToClassList(LOW_BAR_CLASS);
        }
    }

    /// <summary>
    ///     Container for a progress bar row components
    /// </summary>
    public class ProgressBarRow
    {
        public VisualElement Container { get; set; }
        public Label NameLabel { get; set; }
        public ProgressBar ProgressBar { get; set; }
        public Label ValueLabel { get; set; }
    }
}