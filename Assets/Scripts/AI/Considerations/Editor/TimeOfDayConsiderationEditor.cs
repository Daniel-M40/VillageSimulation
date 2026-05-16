using Enum;
using UnityEditor;
using UnityEngine;

namespace AI.Considerations.Editor
{
    [CustomEditor(typeof(TimeOfDayConsideration))]
    public class TimeOfDayConsiderationEditor : UnityEditor.Editor
    {
        private SerializedProperty _startHour;
        private SerializedProperty _endHour;
        private SerializedProperty _wrapsMidnight;
        private SerializedProperty _curvePreset;
        private SerializedProperty _curve;

        private void OnEnable()
        {
            _startHour = serializedObject.FindProperty("startHour");
            _endHour = serializedObject.FindProperty("endHour");
            _wrapsMidnight = serializedObject.FindProperty("wrapsMidnight");
            _curvePreset = serializedObject.FindProperty("curvePreset");
            _curve = serializedObject.FindProperty("curve");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            var consideration = (TimeOfDayConsideration)target;

            EditorGUILayout.LabelField("Time Window", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(_startHour);
            EditorGUILayout.PropertyField(_endHour);
            EditorGUILayout.PropertyField(_wrapsMidnight);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Curve Preset", EditorStyles.boldLabel);

            EditorGUI.BeginChangeCheck();
            EditorGUILayout.PropertyField(_curvePreset);
            bool presetChanged = EditorGUI.EndChangeCheck();

            var preset = (ECurvePreset)_curvePreset.enumValueIndex;
            ShowPresetDescription(preset);

            if (preset != ECurvePreset.Custom)
            {
                if (GUILayout.Button("Apply Preset", GUILayout.Height(30)))
                {
                    consideration.ApplyPreset();
                    EditorUtility.SetDirty(consideration);
                }
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Response Curve", EditorStyles.boldLabel);

            EditorGUI.BeginDisabledGroup(preset != ECurvePreset.Custom);
            EditorGUILayout.PropertyField(_curve);
            EditorGUI.EndDisabledGroup();

            if (preset != ECurvePreset.Custom)
            {
                EditorGUILayout.HelpBox(
                    "Curve editing disabled. Switch to 'Custom' to edit manually.",
                    MessageType.Info
                );
            }

            serializedObject.ApplyModifiedProperties();

            if (presetChanged && preset != ECurvePreset.Custom)
            {
                consideration.ApplyPreset();
                EditorUtility.SetDirty(consideration);
            }
        }

        private void ShowPresetDescription(ECurvePreset preset)
        {
            string description = preset switch
            {
                ECurvePreset.TimeAny =>
                    "Neutral time preference. Action is valid at any hour with mild variation.",

                ECurvePreset.TimeDayActive =>
                    "Strong daytime preference. Peaks around mid-day, low utility at night.",

                ECurvePreset.TimeNightActive =>
                    "Strong night-time preference. Peaks during late night and early morning.",

                ECurvePreset.TimeDayBias =>
                    "Daytime preferred but flexible. Still usable outside the main window.",

                ECurvePreset.TimeNightBias =>
                    "Evening and night biased, but not strictly nocturnal.",

                ECurvePreset.Custom =>
                    "Manually define your own time-of-day response curve.",

                _ => null
            };

            if (!string.IsNullOrEmpty(description))
                EditorGUILayout.HelpBox(description, MessageType.Info);
        }

    }
}
