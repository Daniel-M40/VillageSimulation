using System.Collections.Generic;
using System.Linq;
using AI.Data;
using UnityEditor;
using UnityEngine;

namespace AI.Editor
{
    public class GoapChainVisualiser : EditorWindow
    {
        private AgentGoalData[] _goals;
        private AgentActionData[] _actions;
        private int _selectedGoalIndex;
        private Vector2 _scrollPos;

        // Known system beliefs
        private static readonly HashSet<string> SystemBeliefNames = new()
        {
            "nothing", "agentIdle", "agentMoving"
        };

        [MenuItem("Window/AI/GOAP Chain Viewer")]
        public static void ShowWindow()
        {
            GetWindow<GoapChainVisualiser>("GOAP Chain Viewer");
        }

        private void OnEnable()
        {
            RefreshData();
        }

        private void OnFocus()
        {
            RefreshData();
        }

        private void RefreshData()
        {
            _goals = LoadAll<AgentGoalData>();
            _actions = LoadAll<AgentActionData>();
        }

        private void OnGUI()
        {
            EditorGUILayout.Space(4);

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Refresh", GUILayout.Width(70)))
                RefreshData();

            if (_goals == null || _goals.Length == 0)
            {
                EditorGUILayout.LabelField("No goals found in project.");
                EditorGUILayout.EndHorizontal();
                return;
            }

            var goalNames = _goals.Select(g => g.goalName).ToArray();
            _selectedGoalIndex = Mathf.Clamp(_selectedGoalIndex, 0, _goals.Length - 1);
            _selectedGoalIndex = EditorGUILayout.Popup("Goal", _selectedGoalIndex, goalNames);
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(6);

            _scrollPos = EditorGUILayout.BeginScrollView(_scrollPos);
            DrawGoalChain(_goals[_selectedGoalIndex]);
            EditorGUILayout.EndScrollView();
        }

        private void DrawGoalChain(AgentGoalData goal)
        {
            // Goal header
            DrawClickableLabel($"Goal: {goal.goalName}", goal, EditorStyles.boldLabel, 0);

            if (goal.desiredEffectBeliefKey == null)
            {
                DrawColoredLabel("  (no desired effect key assigned)", Color.red, 1);
                return;
            }

            DrawLabel($"Desired Effect: {goal.desiredEffectBeliefKey.name}", 1);

            // Find all actions that produce this effect
            var producingActions = FindActionsProducingEffect(goal.desiredEffectBeliefKey);

            if (producingActions.Count == 0)
            {
                DrawColoredLabel($"  No action produces '{goal.desiredEffectBeliefKey.name}'", Color.red, 2);
                return;
            }

            // Track visited to prevent infinite recursion
            var visited = new HashSet<AgentActionData>();

            foreach (var action in producingActions)
            {
                DrawActionNode(action, 2, visited);
            }
        }

        private void DrawActionNode(AgentActionData action, int indent, HashSet<AgentActionData> visited)
        {
            if (visited.Contains(action))
            {
                DrawColoredLabel($"Action: {action.actionName} (circular reference)", Color.yellow, indent);
                return;
            }

            visited.Add(action);

            // Action header with click-to-select
            DrawClickableLabel($"Action: {action.actionName} (cost: {action.priority})", action,
                EditorStyles.boldLabel, indent);

            // Effects
            if (action.effectKeys != null)
            {
                foreach (var effectKey in action.effectKeys)
                {
                    if (effectKey != null)
                        DrawColoredLabel($"Effect: {effectKey.name}", new Color(0.3f, 0.8f, 0.3f), indent + 1);
                }
            }

            // Required object
            if (action.requiredObjectType != null)
            {
                DrawLabel($"RequiredObject: {action.requiredObjectType.name}", indent + 1);
            }

            // Preconditions — recurse
            if (action.preconditionKeys != null && action.preconditionKeys.Count > 0)
            {
                foreach (var precondKey in action.preconditionKeys)
                {
                    if (precondKey == null)
                    {
                        DrawColoredLabel("Precondition: (null)", Color.red, indent + 1);
                        continue;
                    }

                    DrawLabel($"Precondition: {precondKey.name}", indent + 1);

                    // Is it a system belief?
                    if (SystemBeliefNames.Contains(precondKey.name))
                    {
                        DrawColoredLabel("(system belief)", new Color(0.8f, 0.8f, 0.3f), indent + 2);
                        continue;
                    }

                    // Find actions that produce this precondition
                    var providers = FindActionsProducingEffect(precondKey);

                    if (providers.Count == 0)
                    {
                        DrawColoredLabel("No action produces this (sensor/belief only)",
                            new Color(0.8f, 0.8f, 0.3f), indent + 2);
                    }
                    else
                    {
                        foreach (var provider in providers)
                        {
                            DrawActionNode(provider, indent + 2, visited);
                        }
                    }
                }
            }
            else
            {
                DrawLabel("Preconditions: none", indent + 1);
            }

            visited.Remove(action);
        }

        private List<AgentActionData> FindActionsProducingEffect(StringKey effectKey)
        {
            var result = new List<AgentActionData>();
            if (_actions == null || effectKey == null) return result;

            foreach (var action in _actions)
            {
                if (action.effectKeys == null) continue;
                if (action.effectKeys.Contains(effectKey))
                    result.Add(action);
            }

            return result;
        }

        private void DrawLabel(string text, int indent)
        {
            EditorGUILayout.BeginHorizontal();
            GUILayout.Space(indent * 16);
            EditorGUILayout.LabelField(text);
            EditorGUILayout.EndHorizontal();
        }

        private void DrawColoredLabel(string text, Color color, int indent)
        {
            var style = new GUIStyle(EditorStyles.label) { normal = { textColor = color } };
            EditorGUILayout.BeginHorizontal();
            GUILayout.Space(indent * 16);
            EditorGUILayout.LabelField(text, style);
            EditorGUILayout.EndHorizontal();
        }

        private void DrawClickableLabel(string text, Object asset, GUIStyle baseStyle, int indent)
        {
            EditorGUILayout.BeginHorizontal();
            GUILayout.Space(indent * 16);

            if (GUILayout.Button(text, baseStyle))
            {
                EditorGUIUtility.PingObject(asset);
                Selection.activeObject = asset;
            }

            EditorGUILayout.EndHorizontal();
        }

        private static T[] LoadAll<T>() where T : ScriptableObject
        {
            return AssetDatabase.FindAssets($"t:{typeof(T).Name}")
                .Select(AssetDatabase.GUIDToAssetPath)
                .Select(AssetDatabase.LoadAssetAtPath<T>)
                .Where(a => a != null)
                .ToArray();
        }
    }
}
