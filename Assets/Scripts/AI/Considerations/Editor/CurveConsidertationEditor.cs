using Enum;
using UnityEditor;
using UnityEngine;

namespace AI.Considerations.Editor
{
    [CustomEditor(typeof(CurveConsideration))]
    public class CurveConsiderationEditor : UnityEditor.Editor
    {
        private SerializedProperty _contextKeyProp;
        private SerializedProperty _curvePresetProp;
        private SerializedProperty _curveProp;

        private bool _hideApplyBtn;

        private void OnEnable()
        {
            _contextKeyProp = serializedObject.FindProperty("contextKey");
            _curvePresetProp = serializedObject.FindProperty("curvePreset");
            _curveProp = serializedObject.FindProperty("curve");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            var consideration = (CurveConsideration)target;

            // Context Key
            EditorGUILayout.LabelField("Context Configuration", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(_contextKeyProp);
            EditorGUILayout.Space();

            // Curve Preset Section
            EditorGUILayout.LabelField("Curve Preset", EditorStyles.boldLabel);

            EditorGUI.BeginChangeCheck();
            EditorGUILayout.PropertyField(_curvePresetProp);
            var presetChanged = EditorGUI.EndChangeCheck();

            var currentPreset = (ECurvePreset)_curvePresetProp.enumValueIndex;

            // Show description
            ShowPresetDescription(currentPreset);

            // Apply preset button
            if (currentPreset != ECurvePreset.Custom)
            {
                EditorGUILayout.Space();
                if (!_hideApplyBtn && GUILayout.Button("Apply Preset", GUILayout.Height(30)))
                {
                    consideration.ApplyPreset();
                    EditorUtility.SetDirty(consideration);

                    _hideApplyBtn = true;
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

            serializedObject.ApplyModifiedProperties();

            if (presetChanged)
            {
                _hideApplyBtn = false;

                // Auto-apply preset if changed
                if (currentPreset != ECurvePreset.Custom)
                {
                    consideration.ApplyPreset();
                    EditorUtility.SetDirty(consideration);
                }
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