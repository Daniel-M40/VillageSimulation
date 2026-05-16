using AI;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(GoapAgent))]
public class GOAPAgentInspector : Editor
{
    public override void OnInspectorGUI()
    {
        var agent = (GoapAgent)target;

        EditorGUILayout.Space();
        DrawDefaultInspector();

        EditorGUILayout.Space();

        if (agent.CurrentGoal != null)
        {
            EditorGUILayout.LabelField("Current Goal:", EditorStyles.boldLabel);
            EditorGUILayout.BeginHorizontal();
            GUILayout.Space(10);
            EditorGUILayout.LabelField(agent.CurrentGoal.Name);
            EditorGUILayout.EndHorizontal();
        }

        EditorGUILayout.Space();

        // Show current action
        EditorGUILayout.LabelField("Current Action:", EditorStyles.boldLabel);
        EditorGUILayout.BeginHorizontal();
        GUILayout.Space(10);
        EditorGUILayout.LabelField(agent.CurrentAction?.Name);
        EditorGUILayout.EndHorizontal();
    

        EditorGUILayout.Space();

        // Show current plan
        if (agent.ActionPlan != null)
        {
            EditorGUILayout.LabelField("Plan Stack:", EditorStyles.boldLabel);
            foreach (var a in agent.ActionPlan.Actions)
            {
                EditorGUILayout.BeginHorizontal();
                GUILayout.Space(10);
                EditorGUILayout.LabelField(a.Name);
                EditorGUILayout.EndHorizontal();
            }
        }

        EditorGUILayout.Space();
    }
}