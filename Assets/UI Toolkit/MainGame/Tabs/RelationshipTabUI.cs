using System.Collections.Generic;
using AI;
using Components.Relationship;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI_Toolkit.MainGame.Tabs
{
    public class RelationshipUIData
    {
        public string Name { get; set; }
        public float Opinion { get; set; }
        public float Familiarity { get; set; }
        public Label NameLabel { get; set; }
        public Label FamiliarityLabel { get; set; }  // ADD
        public Label OpinionLabel { get; set; }      // ADD
        public VisualElement OpinionIcon { get; set; }
        public VisualElement FamiliarityIcon { get; set; }
        public VisualElement Row { get; set; }
    }

    public class RelationshipTabUI
    {
        private readonly Color _lowFamiliarityColour = new Color(0.6f, 0.6f, 0.6f);     // Grey
        private readonly Color _midFamiliarityColour = new Color(1f, 0.9f, 0.2f);       // Yellow
        private readonly Color _highFamiliarityColour = new Color(0.3f, 1f, 0.3f);      // Green
    
        // Opinion colors
        private readonly Color _negativeOpinionColour = new Color(1f, 0.3f, 0.3f);      // Red
        private readonly Color _neutralOpinionColour = new Color(1f, 0.9f, 0.2f);       // Yellow
        private readonly Color _positiveOpinionColour = new Color(0.3f, 1f, 0.3f);      // Green
        
        private const float ColourTransitionSpeed = 2f;

        private readonly VisualElement _container;
        [CanBeNull] private GoapAgent _agent;

        private readonly Dictionary<string, RelationshipUIData> _entries = new();
        private readonly Dictionary<string, Color> _currentFamiliarityIconColours = new();
        private readonly Dictionary<string, Color> _currentOpinionIconColours = new();

        public RelationshipTabUI(VisualElement container)
        {
            _container = container;
        }

        public void Initialise(GoapAgent agent)
        {
            _agent = agent;
            _entries.Clear();
            _currentFamiliarityIconColours.Clear();
            _currentOpinionIconColours.Clear();
            _container?.Clear();
        }

        public void Update(GoapAgent agent)
        {
            if (agent != _agent)
                Initialise(agent);

            if (_agent == null) return;

            var relationshipComponent = _agent.GetRelationshipComponent();
            if (relationshipComponent == null) return;

            foreach (var pair in relationshipComponent.GetAllRelationships())
            {
                var name = pair.Key;
                var data = pair.Value;

                if (!_entries.ContainsKey(name))
                {
                    var entry = CreateRow(name);
                    _entries[name] = entry;
                    _currentFamiliarityIconColours[name] = _lowFamiliarityColour;
                    _currentOpinionIconColours[name] = _neutralOpinionColour;
                    _container.Add(entry.Row);
                }

                var uiData = _entries[name];
                uiData.Familiarity = data.familiarity;
                uiData.Opinion = data.opinion;

                // Lerp familiarity icon color
                var targetFamiliarityColor = FamiliarityToColor(data.familiarity);
                _currentFamiliarityIconColours[name] = Color.Lerp(
                    _currentFamiliarityIconColours[name], 
                    targetFamiliarityColor, 
                    Time.deltaTime * ColourTransitionSpeed
                );

                // Lerp opinion icon color
                var targetOpinionColor = OpinionToColor(data.opinion);
                _currentOpinionIconColours[name] = Color.Lerp(
                    _currentOpinionIconColours[name], 
                    targetOpinionColor, 
                    Time.deltaTime * ColourTransitionSpeed
                );

                // Apply colours to icons
                uiData.FamiliarityIcon.style.unityBackgroundImageTintColor = new StyleColor(_currentFamiliarityIconColours[name]);
                uiData.OpinionIcon.style.unityBackgroundImageTintColor = new StyleColor(_currentOpinionIconColours[name]);
                
                // Update labels
                uiData.NameLabel.text = name;
                uiData.FamiliarityLabel.text = $"{data.familiarity:F0}";
                uiData.OpinionLabel.text = $"{data.opinion:F0}";
            }
        }
        private RelationshipUIData CreateRow(string name)
        {
            var row = new VisualElement();
            row.AddToClassList("relationship-row");
            
            var nameLabel = new Label(name);
            nameLabel.AddToClassList("relationship-name");

            // Familiarity icon + label
            var familiarityIcon = new VisualElement
            {
                style =
                {
                    unityBackgroundImageTintColor = new StyleColor(_lowFamiliarityColour)
                }
            };
            familiarityIcon.AddToClassList("familiarity-icon");
            
            var familiarityLabel = new Label("0");
            familiarityLabel.AddToClassList("relationship-value");
            
            // Opinion icon + label
            var opinionIcon = new VisualElement
            {
                style =
                {
                    unityBackgroundImageTintColor = new StyleColor(_neutralOpinionColour)
                }
            };
            opinionIcon.AddToClassList("opinion-icon");
            
            var opinionLabel = new Label("0");
            opinionLabel.AddToClassList("relationship-value");

            // Add to row
            row.Add(nameLabel);
            row.Add(familiarityIcon);
            row.Add(familiarityLabel);
            row.Add(opinionIcon);
            row.Add(opinionLabel);

            return new RelationshipUIData
            {
                Name = name,
                NameLabel = nameLabel,
                FamiliarityLabel = familiarityLabel,
                OpinionLabel = opinionLabel,
                FamiliarityIcon = familiarityIcon,
                OpinionIcon = opinionIcon,
                Row = row
            };
        }

        private Color FamiliarityToColor(float familiarity)
        {
            float t = Mathf.Clamp01(familiarity / 100f);

            if (t <= 0.5f)
                return Color.Lerp(_lowFamiliarityColour, _midFamiliarityColour, t * 2f);

            return Color.Lerp(_midFamiliarityColour, _highFamiliarityColour, (t - 0.5f) * 2f);
        }

        private Color OpinionToColor(float opinion)
        {
            // Map -100..100 to 0..1
            float t = Mathf.Clamp01((opinion + 100f) / 200f);  

            if (t <= 0.5f)
                return Color.Lerp(_negativeOpinionColour, _neutralOpinionColour, t * 2f);

            return Color.Lerp(_neutralOpinionColour, _positiveOpinionColour, (t - 0.5f) * 2f);
        }
    }
}