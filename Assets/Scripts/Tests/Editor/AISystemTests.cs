using System.Collections.Generic;
using AI;
using AI.Considerations;
using AI.Data;
using Components.Blackboard;
using Level.World.Level;
using MapGenerationSystem;
using NUnit.Framework;
using UnityEngine;

namespace Tests.Editor
{
    /// <summary>
    /// Edit Mode unit tests for core AI and simulation systems.
    /// These tests validate isolated logic without requiring a running scene.
    /// </summary>
    public class AISystemTests
    {
        #region Helpers

        /// <summary>
        /// Creates a StringKey ScriptableObject with the given name.
        /// Using ScriptableObject.CreateInstance avoids needing asset pipeline.
        /// </summary>
        private static StringKey CreateKey(string keyName)
        {
            var key = ScriptableObject.CreateInstance<StringKey>();
            // StringKey inherits ScriptableObject; .name is the SO name field
            key.name = keyName;
            return key;
        }

        /// <summary>
        /// Creates a BlackboardDataSO with specified defaults.
        /// </summary>
        private static BlackboardDataSO CreateBlackboardDef(string defName, float defaultVal = 100f, int min = 0, int max = 100)
        {
            var def = ScriptableObject.CreateInstance<BlackboardDataSO>();
            def.name = defName;
            def.defaultValue = defaultVal;
            def.minValue = min;
            def.maxValue = max;
            def.debugLog = false;
            return def;
        }

        /// <summary>
        /// Creates a ConstantConsideration that always returns the given value.
        /// Useful for test fixtures where you need a predictable consideration score.
        /// </summary>
        private static ConstantConsideration CreateConstantConsideration(float value)
        {
            var consideration = ScriptableObject.CreateInstance<ConstantConsideration>();
            consideration.value = value;
            return consideration;
        }

        /// <summary>
        /// Creates an AgentBelief with a controllable condition.
        /// </summary>
        private static AgentBelief CreateBelief(string keyName, bool evaluatesTo = false)
        {
            var key = CreateKey(keyName);
            return new AgentBelief.Builder(key)
                .WithCondition(() => evaluatesTo)
                .Build();
        }

        /// <summary>
        /// Creates a minimal AgentAction via the Builder, with specified preconditions and effects.
        /// Uses an IdleStrategy-like stub to avoid MonoBehaviour dependencies.
        /// </summary>
        private static AgentAction CreateAction(string name, float priority,
            HashSet<AgentBelief> preconditions, HashSet<AgentBelief> effects)
        {
            var builder = new AgentAction.Builder(name)
                .WithCost(priority);

            foreach (var pre in preconditions)
                builder.AddPrecondition(pre);

            foreach (var eff in effects)
                builder.AddEffect(eff);

            return builder.Build();
        }

        #endregion

        #region UT-01 / UT-02: ConstantConsideration (stand-in for CurveConsideration without GoapContext)

        [Test]
        public void ConstantConsideration_ReturnsConfiguredValue()
        {
            // ConstantConsideration doesn't need a GoapContext, so we can test it directly.
            // This validates the Consideration.Evaluate contract.
            var consideration = CreateConstantConsideration(0.75f);

            var result = consideration.Evaluate(null);

            Assert.AreEqual(0.75f, result, 0.001f);
        }

        [Test]
        public void ConstantConsideration_ZeroValue_ReturnsZero()
        {
            var consideration = CreateConstantConsideration(0f);

            var result = consideration.Evaluate(null);

            Assert.AreEqual(0f, result, 0.001f);
        }

        #endregion

        #region UT-03: CompositeConsideration

        [Test]
        public void CompositeConsideration_Multiply_ReturnsProduct()
        {
            var child1 = CreateConstantConsideration(0.8f);
            var child2 = CreateConstantConsideration(0.5f);

            var composite = ScriptableObject.CreateInstance<CompositeConsideration>();
            composite.operation = CompositeConsideration.OperationType.Multiply;
            composite.considerations = new List<Consideration> { child1, child2 };
            composite.allMustBeNonZero = false;

            var result = composite.Evaluate(null);

            Assert.AreEqual(0.4f, result, 0.001f, "0.8 * 0.5 should equal 0.4");
        }

        [Test]
        public void CompositeConsideration_Multiply_ZeroChild_WithAllMustBeNonZero_ReturnsZero()
        {
            var child1 = CreateConstantConsideration(0.8f);
            var child2 = CreateConstantConsideration(0f);

            var composite = ScriptableObject.CreateInstance<CompositeConsideration>();
            composite.operation = CompositeConsideration.OperationType.Multiply;
            composite.considerations = new List<Consideration> { child1, child2 };
            composite.allMustBeNonZero = true;

            var result = composite.Evaluate(null);

            Assert.AreEqual(0f, result, 0.001f,
                "With allMustBeNonZero, any zero child should short-circuit to 0");
        }

        [Test]
        public void CompositeConsideration_Add_ClampedToOne()
        {
            var child1 = CreateConstantConsideration(0.7f);
            var child2 = CreateConstantConsideration(0.8f);

            var composite = ScriptableObject.CreateInstance<CompositeConsideration>();
            composite.operation = CompositeConsideration.OperationType.Add;
            composite.considerations = new List<Consideration> { child1, child2 };
            composite.allMustBeNonZero = false;

            var result = composite.Evaluate(null);

            Assert.AreEqual(1f, result, 0.001f,
                "0.7 + 0.8 = 1.5, clamped to 1.0");
        }

        [Test]
        public void CompositeConsideration_Max_ReturnsHighest()
        {
            var child1 = CreateConstantConsideration(0.3f);
            var child2 = CreateConstantConsideration(0.9f);

            var composite = ScriptableObject.CreateInstance<CompositeConsideration>();
            composite.operation = CompositeConsideration.OperationType.Max;
            composite.considerations = new List<Consideration> { child1, child2 };
            composite.allMustBeNonZero = false;

            var result = composite.Evaluate(null);

            Assert.AreEqual(0.9f, result, 0.001f);
        }

        [Test]
        public void CompositeConsideration_Min_ReturnsLowest()
        {
            var child1 = CreateConstantConsideration(0.3f);
            var child2 = CreateConstantConsideration(0.9f);

            var composite = ScriptableObject.CreateInstance<CompositeConsideration>();
            composite.operation = CompositeConsideration.OperationType.Min;
            composite.considerations = new List<Consideration> { child1, child2 };
            composite.allMustBeNonZero = false;

            var result = composite.Evaluate(null);

            Assert.AreEqual(0.3f, result, 0.001f);
        }

        [Test]
        public void CompositeConsideration_EmptyList_ReturnsZero()
        {
            var composite = ScriptableObject.CreateInstance<CompositeConsideration>();
            composite.operation = CompositeConsideration.OperationType.Multiply;
            composite.considerations = new List<Consideration>();

            var result = composite.Evaluate(null);

            Assert.AreEqual(0f, result, 0.001f);
        }

        #endregion

        #region UT-07: BlackboardInstance

        [Test]
        public void BlackboardInstance_SetValue_ClampsToRange()
        {
            var def = CreateBlackboardDef("Hunger", 80f, 0, 100);
            var instance = new BlackboardInstance(def);

            Assert.AreEqual(80f, instance.GetCurrentValue(), 0.001f, "Initial value from definition");

            instance.SetValue(120f);
            Assert.AreEqual(100f, instance.GetCurrentValue(), 0.001f, "Clamped to max");

            instance.SetValue(-10f);
            Assert.AreEqual(0f, instance.GetCurrentValue(), 0.001f, "Clamped to min");
        }

        [Test]
        public void BlackboardInstance_Increase_AddsAndClamps()
        {
            var def = CreateBlackboardDef("Fatigue", 50f, 0, 100);
            var instance = new BlackboardInstance(def);

            instance.Increase(30f);
            Assert.AreEqual(80f, instance.GetCurrentValue(), 0.001f);

            instance.Increase(50f);
            Assert.AreEqual(100f, instance.GetCurrentValue(), 0.001f, "Should clamp at max");
        }

        [Test]
        public void BlackboardInstance_Decrease_SubtractsAndClamps()
        {
            var def = CreateBlackboardDef("Hunger", 50f, 0, 100);
            var instance = new BlackboardInstance(def);

            instance.Decrease(20f);
            Assert.AreEqual(30f, instance.GetCurrentValue(), 0.001f);

            instance.Decrease(100f);
            Assert.AreEqual(0f, instance.GetCurrentValue(), 0.001f, "Should clamp at min");
        }

        [Test]
        public void BlackboardInstance_GetCurrentValueNormalised_ReturnsCorrectRatio()
        {
            var def = CreateBlackboardDef("Health", 50f, 0, 100);
            var instance = new BlackboardInstance(def);

            Assert.AreEqual(0.5f, instance.GetCurrentValueNormalised(), 0.001f);

            instance.SetValue(0f);
            Assert.AreEqual(0f, instance.GetCurrentValueNormalised(), 0.001f);

            instance.SetValue(100f);
            Assert.AreEqual(1f, instance.GetCurrentValueNormalised(), 0.001f);
        }

        #endregion

        #region UT-08: AgentBelief

        [Test]
        public void AgentBelief_EvaluatesConditionCorrectly()
        {
            var key = CreateKey("TestBelief");
            var conditionState = false;

            var belief = new AgentBelief.Builder(key)
                .WithCondition(() => conditionState)
                .Build();

            Assert.IsFalse(belief.Evaluate(), "Should be false initially");

            conditionState = true;
            Assert.IsTrue(belief.Evaluate(), "Should be true after condition changes");
        }

        [Test]
        public void AgentBelief_LocationReturnsConfiguredValue()
        {
            var key = CreateKey("LocationBelief");
            var targetPos = new Vector3(10f, 20f, 30f);

            var belief = new AgentBelief.Builder(key)
                .WithCondition(() => true)
                .WithLocation(() => targetPos)
                .Build();

            Assert.AreEqual(targetPos, belief.Location);
        }

        #endregion

        #region UT-09: AgentAction Builder

        [Test]
        public void AgentAction_Builder_SetsPropertiesCorrectly()
        {
            var precondition = CreateBelief("AtFoodStorage", true);
            var effect = CreateBelief("HungerSatisfied", false);

            var action = new AgentAction.Builder("EatAtChair")
                .WithCost(2f)
                .AddPrecondition(precondition)
                .AddEffect(effect)
                .Build();

            Assert.AreEqual("EatAtChair", action.Name);
            Assert.AreEqual(2f, action.Priority, 0.001f);
            Assert.IsTrue(action.Preconditions.Contains(precondition));
            Assert.IsTrue(action.Effects.Contains(effect));
        }

        [Test]
        public void AgentAction_Clone_PreservesBeliefReferences()
        {
            var precondition = CreateBelief("AtFoodStorage", true);
            var effect = CreateBelief("HungerSatisfied", false);

            var original = new AgentAction.Builder("EatAtChair")
                .WithCost(2f)
                .AddPrecondition(precondition)
                .AddEffect(effect)
                .Build();

            var clone = original.Clone(System.Guid.Empty);

            Assert.AreEqual(original.Name, clone.Name);
            Assert.AreEqual(original.Priority, clone.Priority, 0.001f);
            Assert.IsTrue(clone.Preconditions.Contains(precondition),
                "Clone should share precondition belief references");
            Assert.IsTrue(clone.Effects.Contains(effect),
                "Clone should share effect belief references");
        }

        #endregion

        #region UT-10: AgentGoal Builder

        [Test]
        public void AgentGoal_Builder_SetsAllProperties()
        {
            var consideration = CreateConstantConsideration(0.85f);
            var desiredEffect = CreateBelief("HungerSatisfied", false);

            var goal = new AgentGoal.Builder("KeepHungerUp", EGoalCategory.Survival)
                .WithConsideration(consideration)
                .WithDesiredEffect(desiredEffect)
                .WithCooldown(5f)
                .Build();

            Assert.AreEqual("KeepHungerUp", goal.Name);
            Assert.AreEqual(EGoalCategory.Survival, goal.GoalCategory);
            Assert.AreEqual(5f, goal.CooldownSeconds, 0.001f);
            Assert.IsTrue(goal.DesiredEffects.Contains(desiredEffect));
            Assert.AreEqual(0.85f, goal.Consideration.Evaluate(null), 0.001f);
        }

        #endregion

        #region UT-11: PoissonDiscSampling

        [Test]
        public void PoissonDiscSampling_AllPointsRespectMinimumSpacing()
        {
            var radius = 10f;
            var regionSize = new Vector2(100f, 100f);

            // Set a deterministic seed for reproducibility
            Random.InitState(42);
            var points = PoissonDiscSampling.GeneratePoints(radius, regionSize);

            Assert.IsTrue(points.Count > 0, "Should generate at least one point");

            // Check every pair of points
            for (var i = 0; i < points.Count; i++)
            {
                for (var j = i + 1; j < points.Count; j++)
                {
                    var distance = Vector2.Distance(points[i], points[j]);
                    Assert.GreaterOrEqual(distance, radius,
                        $"Points {i} ({points[i]}) and {j} ({points[j]}) are {distance:F2} apart, " +
                        $"below minimum spacing of {radius}");
                }
            }
        }

        [Test]
        public void PoissonDiscSampling_AllPointsWithinBounds()
        {
            var radius = 5f;
            var regionSize = new Vector2(50f, 50f);

            Random.InitState(123);
            var points = PoissonDiscSampling.GeneratePoints(radius, regionSize);

            foreach (var point in points)
            {
                Assert.GreaterOrEqual(point.x, 0f, $"Point {point} x below 0");
                Assert.Less(point.x, regionSize.x, $"Point {point} x exceeds region width");
                Assert.GreaterOrEqual(point.y, 0f, $"Point {point} y below 0");
                Assert.Less(point.y, regionSize.y, $"Point {point} y exceeds region height");
            }
        }

        [Test]
        public void PoissonDiscSampling_DeterministicWithSameSeed()
        {
            var radius = 8f;
            var regionSize = new Vector2(80f, 80f);

            Random.InitState(999);
            var points1 = PoissonDiscSampling.GeneratePoints(radius, regionSize);

            Random.InitState(999);
            var points2 = PoissonDiscSampling.GeneratePoints(radius, regionSize);

            Assert.AreEqual(points1.Count, points2.Count, "Same seed should produce same point count");

            for (var i = 0; i < points1.Count; i++)
            {
                Assert.AreEqual(points1[i].x, points2[i].x, 0.001f);
                Assert.AreEqual(points1[i].y, points2[i].y, 0.001f);
            }
        }

        #endregion

        #region UT-12: Node (GOAP Planner internals)

        [Test]
        public void Node_IsLeafDead_WhenNoLeavesAndNoAction()
        {
            var effects = new HashSet<AgentBelief>();
            var node = new Node(null, null, effects, 0);

            Assert.IsTrue(node.IsLeafDead, "Root node with no action and no leaves should be dead");
        }

        [Test]
        public void Node_IsNotLeafDead_WhenHasAction()
        {
            var effects = new HashSet<AgentBelief>();
            var action = new AgentAction.Builder("TestAction").Build();
            var node = new Node(null, action, effects, 1f);

            Assert.IsFalse(node.IsLeafDead, "Node with an action should not be a dead leaf");
        }

        [Test]
        public void Node_CostAccumulates()
        {
            var effects = new HashSet<AgentBelief>();
            var parent = new Node(null, null, effects, 0);
            var action = new AgentAction.Builder("Move").WithCost(3f).Build();
            var child = new Node(parent, action, effects, parent.Cost + action.Priority);

            Assert.AreEqual(3f, child.Cost, 0.001f);
        }

        #endregion

        #region UT-13: ActionPlan

        [Test]
        public void ActionPlan_StoresGoalAndActions()
        {
            var consideration = CreateConstantConsideration(0.5f);
            var goalEffect = CreateBelief("HungerSatisfied");

            var goal = new AgentGoal.Builder("KeepHungerUp", EGoalCategory.Survival)
                .WithConsideration(consideration)
                .WithDesiredEffect(goalEffect)
                .Build();

            var action1 = new AgentAction.Builder("MoveToFood").WithCost(1f).Build();
            var action2 = new AgentAction.Builder("Eat").WithCost(2f).Build();

            var stack = new Stack<AgentAction>();
            stack.Push(action2);
            stack.Push(action1);

            var plan = new ActionPlan(goal, stack, 3f);

            Assert.AreEqual(goal, plan.AgentGoal);
            Assert.AreEqual(3f, plan.TotalCost, 0.001f);
            Assert.AreEqual(2, plan.Actions.Count);
            Assert.AreEqual("MoveToFood", plan.Actions.Pop().Name, "First action should be MoveToFood");
            Assert.AreEqual("Eat", plan.Actions.Pop().Name, "Second action should be Eat");
        }

        #endregion
    }
}