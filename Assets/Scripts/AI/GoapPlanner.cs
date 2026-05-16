using System;
using System.Collections.Generic;
using System.Linq;
using Level;
using UnityEngine;
using Random = UnityEngine.Random;

namespace AI
{
    public interface IGoapPlanner
    {
        ActionPlan Plan(GoapAgent agent, HashSet<AgentAction> actions, HashSet<AgentGoal> goals,
            AgentGoal mostRecentGoal = null);
    }

    public class GoapPlanner : IGoapPlanner
    {
        private bool debug = false;
        
        public ActionPlan Plan(GoapAgent agent, HashSet<AgentAction> actions, HashSet<AgentGoal> goals,
            AgentGoal mostRecentGoal = null)
        {
            //set debug flag
            debug = agent.logDebug;
            
            if (agent.logDebug)
            {
                Debug.LogWarning($"[GoapPlanner] NEW PLAN ---------------------------------------");
            }
            
            var orderedGoals = goals
                .OrderBy(g =>
                {
                    var utility = g.Consideration.Evaluate(agent.Context);
                    if (g == mostRecentGoal) utility -= 0.1f;
                    if (g.ShowDebugEvaluationLog) Debug.Log($"{g.Name}:  {utility}");
                    return utility;
                })
                .ToList();

            if (agent.logDebug)
            {
                Debug.LogWarning($"[GoapPlanner] Ordered Goals {orderedGoals.Count} goals ");
            }
            
            // Occasionally skip the obvious top choice
            // This gives the entity more human like behaviour instead of just picking the most optimal choice
            var startIndex = 0;

            /*// 75% of the time: normal behaviour (try #1 first)
            var roll = Random.value;

            // 15% chance: try #2 first
            if (roll < 0.15f) startIndex = 1;

            // 10% chance: try #3 first
            else if (roll < 0.25f) startIndex = 2;*/

            for (var i = startIndex; i < orderedGoals.Count; i++)
            {
                if (agent.logDebug)
                {
                    Debug.LogWarning($"[GoapPlanner] Try Plan for Goal {orderedGoals[i].Name}");
                }
                
                var plan = TryPlanForGoal(agent, actions, orderedGoals[i]);
                
                if (plan != null)
                {
                    if (agent.logDebug)
                    {
                        Debug.LogWarning($"[GoapPlanner] END OF PLAN ---------------------------------------");
                    }
                    
                    return plan;
                }
                
                if (agent.logDebug)
                {
                    Debug.LogWarning($"[GoapPlanner] Try Plan for goal FAILED {orderedGoals[i].Name}");
                }
            }

            if (agent.logDebug)
            {
                Debug.LogWarning($"[GoapPlanner] Couldnt plan for ANY Goal");
                Debug.LogWarning($"[GoapPlanner] END OF PLAN ---------------------------------------");
            }
            return null;
        }

        private ActionPlan TryPlanForGoal(GoapAgent agent, HashSet<AgentAction> actions, AgentGoal goal)
        {
            var goalNode = new Node(null, null, goal.DesiredEffects, 0);
            
            // Try to find a valid action sequence
            if (!FindPath(goalNode, actions, agent))
            {
                if (agent.logDebug)
                {
                    Debug.LogWarning($"[GoapPlanner] FindPath FALSE - {goalNode.Action.Name}");
                }
                
                return null;
            }

            
            if (goalNode.IsLeafDead)
                return null;

            var actionStack = new Stack<AgentAction>();
            
            try
            {
                var currentNode = goalNode;
                while (currentNode.Leaves.Count > 0)
                {
                    var cheapestLeaf = currentNode.Leaves.OrderBy(leaf => leaf.Cost).First();
                    currentNode = cheapestLeaf;

                    var templateAction = cheapestLeaf.Action;

                    // if actions need reservation this will be done when the
                    // agent starts the action not during planning
                    var actionInstance = templateAction.Clone(Guid.Empty);
                    actionStack.Push(actionInstance);
                }

                return new ActionPlan(goal, actionStack, goalNode.Cost);
            }
            catch (Exception)
            {
                if (debug)
                {
                    Debug.LogWarning($"[GoapPlanner - TryPlanForGoal] Failed to plan during cloning of actions {goal.Name}");
                }
                
                // Planning failed
                return null;
            }
        }

        private bool FindPath(Node parent, HashSet<AgentAction> actions, GoapAgent agent)
        {
            var orderedActions = actions
                // If the action needs a reservation check if we have any objects available otherwise filter them out
                .Where(a => !a.RequiredReservation ||
                            ReservationManager.Instance.GetAvailableObjects(a.RequiredObjectType.name).Count > 0)
                .OrderBy(a => a.Priority - (agent.GetTraitComponent()?.GetActionBias(a.Name) ?? 0f));

            if (debug)
            {
                if (orderedActions.Count() <= 0)
                {
                    Debug.LogWarning($"[GoapPlanner - Find Path] No actions ordered");
                } 
            }
            
            // Go through the action based on priority
            foreach (var action in orderedActions)
            {
                var requiredEffects = parent.RequiredEffects;
                
                if (requiredEffects.Count == 0)
                {
                    if (debug)
                    {
                        Debug.LogWarning($"[GoapPlanner - Find Path] No remaining required effects");
                    }
                    
                    return true;
                }
                
                if (debug)
                {
                    Debug.LogWarning($"[GoapPlanner - Find Path] Required effect for parent {requiredEffects.First().Name}");
                }

                // action has the required effects so recurse into this to check if this action
                // has the required effects for the goal
                if (action.Effects.Any(requiredEffects.Contains))
                {
                    
                    var newRequiredEffects = new HashSet<AgentBelief>(requiredEffects);
                    newRequiredEffects.ExceptWith(action.Effects);
                    newRequiredEffects.UnionWith(action.Preconditions);

                    var newAvailableActions = new HashSet<AgentAction>(actions);
                    newAvailableActions.Remove(action);

                    var newNode = new Node(parent, action, newRequiredEffects, parent.Cost + action.Priority);

                    if (debug)
                    {
                        Debug.LogWarning($"[GoapPlanner - Find Path] Found action with required effect, new node {newNode.Action.Name}");
                    }
                    
                    if (FindPath(newNode, newAvailableActions, agent))
                    {
                        if (debug)
                        {
                            Debug.LogWarning($"[GoapPlanner - Find Path] Found plan add new node {newNode.Action.Name}");
                        }
                        
                        parent.Leaves.Add(newNode);
                        newRequiredEffects.ExceptWith(newNode.Action.Preconditions);
                    }

                    if (newRequiredEffects.Count != 0) continue;
                    if (debug)
                    {
                        Debug.LogWarning($"[GoapPlanner - Find Path] No NEW remaining required effects");
                    }
                        
                    return true;
                }
            }

            if (debug)
            {
                Debug.LogWarning($"[GoapPlanner - Find Path] Parent Leaves Count {parent.Leaves.Count}");
            }
            
            return parent.Leaves.Count > 0;
        }
    }

    public class Node
    {
        public Node(Node parent, AgentAction action, HashSet<AgentBelief> effects, float cost)
        {
            Parent = parent;
            Action = action;
            RequiredEffects = new HashSet<AgentBelief>(effects);
            Leaves = new List<Node>();
            Cost = cost;
        }

        public Node Parent { get; }
        public AgentAction Action { get; }
        public HashSet<AgentBelief> RequiredEffects { get; }
        public List<Node> Leaves { get; }
        public float Cost { get; }

        public bool IsLeafDead => Leaves.Count == 0 && Action == null;
    }

    public class ActionPlan
    {
        public ActionPlan(AgentGoal goal, Stack<AgentAction> actions, float totalCost)
        {
            AgentGoal = goal;
            Actions = actions;
            TotalCost = totalCost;
        }

        public AgentGoal AgentGoal { get; }
        public Stack<AgentAction> Actions { get; }
        public float TotalCost { get; set; }
    }
}