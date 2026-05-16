using System;
using AI.Data;
using Enum;
using UnityEditor;
using UnityEngine;

namespace AI.Editor
{
    [CustomEditor(typeof(AgentActionData))]
    public class AgentActionDataEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            try
            {
                serializedObject.Update();

                var actionData = (AgentActionData)target;

                EditorGUILayout.Space();
                EditorGUILayout.LabelField("Action Definition", EditorStyles.boldLabel);

                EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(AgentActionData.actionName)));
                EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(AgentActionData.priority)));
                EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(AgentActionData.producesThoughts)));

                EditorGUILayout.Space();
                EditorGUILayout.LabelField("Reservation", EditorStyles.boldLabel);

                EditorGUILayout.PropertyField(
                    serializedObject.FindProperty(nameof(AgentActionData.requiredObjectType)));
                EditorGUILayout.PropertyField(
                    serializedObject.FindProperty(nameof(AgentActionData.requiresReservation)));
                EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(AgentActionData.strategyType)));

                EditorGUILayout.Space();
                EditorGUILayout.LabelField("Strategy Settings", EditorStyles.boldLabel);

                switch (actionData.strategyType)
                {
                    case EStrategyType.MOVE:
                        EditorGUILayout.PropertyField(
                            serializedObject.FindProperty(nameof(AgentActionData.locationStrategy)));
                        break;

                    case EStrategyType.IDLE:
                        EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(AgentActionData.duration)));
                        break;

                    case EStrategyType.WANDER:
                        EditorGUILayout.PropertyField(
                            serializedObject.FindProperty(nameof(AgentActionData.wanderRadius)));
                        break;

                    case EStrategyType.SOCIAL:
                    case EStrategyType.CONSUME:
                    {
                        EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(AgentActionData.duration)));
                        EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(AgentActionData.blackboardDataSO)));
                        EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(AgentActionData.incrementTimer)));
                        EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(AgentActionData.increase)));
                        EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(AgentActionData.decrease)));

                        if (actionData.strategyType == EStrategyType.SOCIAL)
                        {
                            EditorGUILayout.LabelField("Relationship Settings", EditorStyles.boldLabel);
                            EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(AgentActionData.relationshipEffectTrigger)));
                        }
                        
                        break;
                    }

                    case EStrategyType.SPAWN:
                        EditorGUILayout.PropertyField(
                            serializedObject.FindProperty(nameof(AgentActionData.locationStrategy)));
                        EditorGUILayout.PropertyField(
                            serializedObject.FindProperty(nameof(AgentActionData.spawnObject)));
                        break;
                }

                EditorGUILayout.Space();
                EditorGUILayout.Space();

                EditorGUILayout.LabelField("Completion Config", EditorStyles.boldLabel);

                EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(AgentActionData.completionEffects)));
                EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(AgentActionData.preconditionKeys)));
                EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(AgentActionData.effectKeys)));
                EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(AgentActionData.description)));

                serializedObject.ApplyModifiedProperties();
            }
            catch (Exception ex)
            {
                Debug.LogError($"{nameof(AgentActionDataEditor)} - Failed to show all fields {ex.Message}");
            }
        }
    }
}