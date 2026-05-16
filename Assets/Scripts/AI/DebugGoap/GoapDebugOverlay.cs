using System.Collections.Generic;
using System.Linq;
using Level;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AI.DebugGoap
{
    /// <summary>
    /// Runtime debug overlay showing GOAP agent state.
    /// Uses OnGUI for simplicity — attach to any active GameObject.
    /// </summary>
    public class GoapDebugOverlay : MonoBehaviour
    {
        [SerializeField] private bool showOnStart;

        private bool _visible;
        private Vector2 _scrollPos;
        private GUIStyle _headerStyle;
        private GUIStyle _labelStyle;
        private GUIStyle _beliefTrueStyle;
        private GUIStyle _beliefFalseStyle;
        private bool _stylesInitialised;

        private void Start()
        {
            _visible = showOnStart;
        }

        private void Update()
        {
            if (Keyboard.current.enterKey.wasPressedThisFrame)
                _visible = !_visible;
        }

        private void InitStyles()
        {
            if (_stylesInitialised) return;

            _headerStyle = new GUIStyle(GUI.skin.label)
            {
                fontStyle = FontStyle.Bold,
                fontSize = 13
            };

            _labelStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 11,
                wordWrap = true
            };

            _beliefTrueStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 11,
                normal = { textColor = Color.green }
            };

            _beliefFalseStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 11,
                normal = { textColor = new Color(0.6f, 0.6f, 0.6f) }
            };

            _stylesInitialised = true;
        }

        private void OnGUI()
        {
            if (!_visible) return;

            InitStyles();

            var agent = GoapAgentSelector.SelectedAgent;
            if (agent == null)
            {
                GUI.Box(new Rect(10, 10, 260, 40), "");
                GUI.Label(new Rect(18, 16, 250, 30), "Click an agent to inspect (Enter to toggle)", _labelStyle);
                return;
            }

            var panelWidth = 320f;
            var panelHeight = Screen.height - 20f;
            var panelRect = new Rect(10, 10, panelWidth, panelHeight);

            GUI.Box(panelRect, "");

            GUILayout.BeginArea(new Rect(panelRect.x + 8, panelRect.y + 8, panelWidth - 16, panelHeight - 16));
            _scrollPos = GUILayout.BeginScrollView(_scrollPos);

            // Agent Name
            GUILayout.Label($"Agent: {agent.EntityName}", _headerStyle);
            GUILayout.Space(4);

            // Current Goal
            DrawCurrentGoal(agent);
            GUILayout.Space(4);

            // Current Action
            DrawCurrentAction(agent);
            GUILayout.Space(4);

            // Plan Stack
            DrawPlanStack(agent);
            GUILayout.Space(6);

            // Top Goal Scores
            DrawGoalScores(agent);
            GUILayout.Space(6);
            
            // Reservation
            DrawReservation(agent);

            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }

        private void DrawCurrentGoal(GoapAgent agent)
        {
            GUILayout.Label("Current Goal", _headerStyle);

            if (agent.CurrentGoal != null)
            {
                var score = agent.CurrentGoal.Consideration != null
                    ? agent.CurrentGoal.Consideration.Evaluate(agent.Context)
                    : 0f;
                GUILayout.Label($"  {agent.CurrentGoal.Name}  (utility: {score:F2})", _labelStyle);
            }
            else
            {
                GUILayout.Label("  None", _labelStyle);
            }
        }

        private void DrawCurrentAction(GoapAgent agent)
        {
            GUILayout.Label("Current Action", _headerStyle);

            if (agent.CurrentAction != null)
            {
                var status = agent.CurrentAction.Complete ? "DONE"
                    : agent.CurrentAction.InProgress ? "IN PROGRESS"
                    : "PENDING";
                GUILayout.Label($"  {agent.CurrentAction.Name}  [{status}]", _labelStyle);
            }
            else
            {
                GUILayout.Label("  Idle", _labelStyle);
            }
        }

        private void DrawPlanStack(GoapAgent agent)
        {
            GUILayout.Label("Plan Stack", _headerStyle);

            if (agent.ActionPlan?.Actions != null && agent.ActionPlan.Actions.Count > 0)
            {
                var i = 0;
                foreach (var action in agent.ActionPlan.Actions)
                {
                    GUILayout.Label($"  {i + 1}. {action.Name}", _labelStyle);
                    i++;
                }
            }
            else
            {
                GUILayout.Label("  (empty)", _labelStyle);
            }
        }

        private void DrawGoalScores(GoapAgent agent)
        {
            const int TOP_N = 10;
            
            GUILayout.Label($"Goal Utility Scores (Top {TOP_N})", _headerStyle);

            var goals = agent.GetAllGoals();
            if (goals == null || goals.Count == 0)
            {
                GUILayout.Label("  No goals", _labelStyle);
                return;
            }

            var scored = new List<(string name, float score)>();
            foreach (var goal in goals)
            {
                if (goal?.Consideration == null) continue;

                var utility = goal.Consideration.Evaluate(agent.Context);
                scored.Add((goal.Name, utility));
            }

            scored = scored.OrderBy(x => x.score).ToList();

            var count = Mathf.Min(TOP_N, scored.Count);
            for (var i = 0; i < count; i++)
            {
                var (name, score) = scored[i];
                var isActive = agent.CurrentGoal != null && agent.CurrentGoal.Name == name;
                var prefix = isActive ? "> " : "  ";
                GUILayout.Label($"{prefix}{name}: {score:F3}", _labelStyle);
            }
        }

        private void DrawReservation(GoapAgent agent)
        {
            GUILayout.Label("Reservations", _headerStyle);

            if (agent.CurrentAction == null || agent.CurrentAction.ReservationId == System.Guid.Empty)
            {
                GUILayout.Label("  None", _labelStyle);
                return;
            }

            var resId = agent.CurrentAction.ReservationId;
            var manager = ReservationManager.Instance;

            if (manager != null && manager.IsValid(resId))
            {
                var obj = manager.GetReservedObject(resId);
                var objName = obj != null ? obj.name : "Unknown";
                GUILayout.Label($"  {objName} (ID: {resId.ToString()[..8]}...)", _labelStyle);
            }
            else
            {
                GUILayout.Label($"  Invalid reservation ({resId.ToString()[..8]}...)", _labelStyle);
            }
        }
    }
}
