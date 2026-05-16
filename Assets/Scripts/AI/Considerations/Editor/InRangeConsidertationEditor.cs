using Enum;
using UnityEditor;
using UnityEngine;

namespace AI.Considerations.Editor
{
    [CustomEditor(typeof(InRangeConsideration))]
    public class InRangeConsiderationEditor : UnityEditor.Editor
    {
        private SerializedProperty _curvePresetProp;
        private SerializedProperty _curveProp;
        private SerializedProperty _targetProp;

        private void OnEnable()
        {
            _targetProp = serializedObject.FindProperty("targetTag");
            _curvePresetProp = serializedObject.FindProperty("curvePreset");
            _curveProp = serializedObject.FindProperty("curve");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            var consideration = (InRangeConsideration)target;

            EditorGUILayout.LabelField("Target Tag", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(_targetProp);
            EditorGUILayout.Space();

            // Curve Preset Section
            EditorGUILayout.LabelField("Curve Preset", EditorStyles.boldLabel);

            EditorGUI.BeginChangeCheck();
            EditorGUILayout.PropertyField(_curvePresetProp);
            var presetChanged = EditorGUI.EndChangeCheck();

            var currentPreset = (ECurvePreset)_curvePresetProp.enumValueIndex;

            ShowPresetDescription(currentPreset);

            if (currentPreset != ECurvePreset.Custom)
            {
                EditorGUILayout.Space();
                if (GUILayout.Button("Apply Preset", GUILayout.Height(30)))
                {
                    consideration.ApplyPreset();
                    EditorUtility.SetDirty(consideration);
                }

                EditorGUILayout.HelpBox(
                    "Curve updates automatically when preset changes. Switch to 'Custom' to manually edit.",
                    MessageType.Info
                );
            }

            EditorGUILayout.Space();

            // Response Curve
            EditorGUILayout.LabelField("Response Curve", EditorStyles.boldLabel);

            EditorGUI.BeginDisabledGroup(currentPreset != ECurvePreset.Custom);
            EditorGUILayout.PropertyField(_curveProp);
            EditorGUI.EndDisabledGroup();

            if (currentPreset != ECurvePreset.Custom)
                EditorGUILayout.HelpBox(
                    "Curve editing disabled. Set preset to 'Custom' to edit manually.",
                    MessageType.Warning
                );

            EditorGUILayout.Space();

            // Utility Buttons
            EditorGUILayout.LabelField("Utilities", EditorStyles.boldLabel);

            if (GUILayout.Button("Smooth Tangents"))
            {
                CurvePresets.SmoothCurve(consideration.curve);
                EditorUtility.SetDirty(consideration);
            }

            serializedObject.ApplyModifiedProperties();

            if (presetChanged && currentPreset != ECurvePreset.Custom)
            {
                consideration.ApplyPreset();
                EditorUtility.SetDirty(consideration);
            }
        }

        private void ShowPresetDescription(ECurvePreset preset)
        {
            var description = preset switch
            {
                ECurvePreset.Linear => "Simple linear: low input = low utility, high input = high utility",
                ECurvePreset.InverseLinear => "Inverse: low input = high utility, high input = low utility",
                ECurvePreset.Hunger => "Stable at high, steep decline near starvation. Urgent below 0.",
                ECurvePreset.Health => "Very sensitive below 0, slow improvement at high values.",
                ECurvePreset.Mood => "Smooth variation, forgiving gradient for emotional states.",
                ECurvePreset.Fatigue => "Steep decline near zero, sharp exhaustion threshold.",
                ECurvePreset.Exponential => "Slow start, rapid increase. Good for rewards.",
                ECurvePreset.Logarithmic => "Rapid start, plateaus. Diminishing returns.",
                ECurvePreset.Custom => "Manually define curve shape.",
                _ => ""
            };

            if (!string.IsNullOrEmpty(description)) EditorGUILayout.HelpBox(description, MessageType.Info);
        }
    }
}