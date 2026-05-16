using System;
using System.Collections.Generic;
using System.Linq;
using AI.Data;
using AI.Strategies.Action;
using Assets.Scripts.Interfaces;
using Components.Blackboard;
using Components.Blackboard.Stats;
using Components.Blackboard.Stats.Effects;
using Components.Relationship;
using Components.Thoughts;
using Components.Thoughts.Data;
using Components.Traits;
using Components.Traits.Components.Traits;
using Enum;
using Event;
using JetBrains.Annotations;
using Level;
using Level.World;
using Level.World.Level;
using Logger;
using SmartObjects;
using UnityEngine;
using Random = UnityEngine.Random;

namespace AI
{
    public class GoapAgent : MonoBehaviour
    {
        private struct ObservationContextResult
        {
            public EObservationContext context;
            public float baseOpinionDelta;
            public string thoughtDescription;

            public ObservationContextResult(EObservationContext ctx, float opinion, string desc)
            {
                context = ctx;
                baseOpinionDelta = opinion;
                thoughtDescription = desc;
            }
        }

        #region Configuration

        [Header("Factory")]
        [SerializeField] private GoapFactory gFactory;

        [Header("Goal & Action Definitions")]
        [SerializeField] private List<AgentGoalData> goalDefinitions;
        [SerializeField] private List<AgentActionData> actionDefinitions;

        [Header("Belief Keys")]
        [SerializeField] private StringKey nothingKey;
        [SerializeField] private StringKey agentIdleKey;
        [SerializeField] private StringKey agentMovingKey;
        [SerializeField] private StringKey noFoodKey;

        [SerializeField] private StringKey planKey;
        [SerializeField] private StringKey observeKey;
        
        // ── EXPERIMENT: Editor-only toggle reference ──────────────────
#if UNITY_EDITOR
        [Header("Experiment Configuration (Editor Only)")]
        [Tooltip("Assign an ExperimentConfig asset to enable controlled experiments. Leave null for default (all systems ON).")]
        [SerializeField] private ExperimentConfig experimentConfig;
#endif
        // ──────────────────────────────────────────────────────────────────
        
        [Header("Logging")]
        [SerializeField] public bool logToFile;
        [SerializeField] public float logInterval = 5;

        #endregion

        #region Internal State

        private HashSet<AgentAction> _actions;
        private HashSet<AgentGoal> _goals;
        private Dictionary<StringKey, AgentBelief> _agentBeliefs;
        private Dictionary<string, BlackboardInstance> _blackboard;
        private BeliefFactory _beliefFactory;

        private bool _initialised;
        private AgentGoal _lastGoal;
        private IGoapPlanner _planner;

        #endregion

        #region Components

        private IMovementComponent _movement;
        private StatsComponent _statsComponent;
        private ThoughtsComponent _thoughtsComponent;
        private TraitsComponent _traitsComponent;
        private RelationshipComponent _relationshipComponent;

        #endregion

        #region Logging

        private CsvLogger _utilityLogger;
        [CanBeNull] private CountdownTimer _logTimer;

        [Header("Debug Log In Planner")]
        [SerializeField] public bool logDebug = false;
        
        #endregion

        #region Runtime State (Observable)
        
        private CountdownTimer _agentFamiliarityTimer;

        private AgentAction _currentAction;
        private AgentGoal _currentGoal;
        private string _entityName = "";
        private string _entityType = "";

        public ActionPlan ActionPlan;
        public GoapContext Context;

        [CanBeNull] public AgentAction CurrentAction => _currentAction;
        [CanBeNull] public AgentGoal CurrentGoal => _currentGoal;
        public string CurrentActionName => _currentAction?.Name ?? "Idle";
        public string CurrentGoalName => _currentGoal?.Name ?? "None";
        public string EntityName => _entityName;
        public string EntityType => _entityType;
        
        public bool IsPerformingAction(string name) => _currentAction?.Name == name;

        public event Action<GoapAgent> OnGoapAgentDisabled;
        
        #endregion

        // ── EXPERIMENT: Helper properties (null config = all ON) ──────────
#if UNITY_EDITOR
        private bool SocialObservationEnabled => experimentConfig == null || experimentConfig.socialObservationEnabled;
        private bool RelationshipEffectsEnabled => experimentConfig == null || experimentConfig.relationshipEffectsEnabled;
        private bool TraitObservationBiasEnabled => experimentConfig == null || experimentConfig.traitObservationBiasEnabled;
        private bool SocialGoalsEnabled => experimentConfig == null || experimentConfig.socialGoalsEnabled;
        private bool CriticalEventAmplificationEnabled => experimentConfig == null || experimentConfig.criticalEventAmplification;
#else
        private bool SocialObservationEnabled => true;
        private bool RelationshipEffectsEnabled => true;
        private bool TraitObservationBiasEnabled => true;
        private bool SocialGoalsEnabled => true;
        private bool CriticalEventAmplificationEnabled => true;
#endif
        // ──────────────────────────────────────────────────────────────────

        #region Lifecycle
        
        private void Awake()
        {
            Context = new GoapContext(this);
            Context.agentSensor.OnAgentDiscovered += HandleAgentDiscovered;
            Context.agentSensor.OnAgentLost += HandleAgentLost;
            Context.agentSensor.OnAgentObserved += HandleAgentObserved;
            
            Context.smartObjectSensor.OnObjectDiscovered += HandleObjectDiscovered;
            Context.smartObjectSensor.OnObjectLost += HandleObjectLost;
            Context.smartObjectSensor.OnSensorInit += Initialise;
            
            _movement = GetComponent<IMovementComponent>();

            _statsComponent = GetComponent<StatsComponent>();
            _thoughtsComponent = GetComponent<ThoughtsComponent>();
            _traitsComponent = GetComponent<TraitsComponent>();
            _relationshipComponent = GetComponent<RelationshipComponent>();

            _planner = gFactory.CreatePlanner();

            _agentBeliefs = new Dictionary<StringKey, AgentBelief>();
            _beliefFactory = new BeliefFactory(this, _agentBeliefs);
            _blackboard = new Dictionary<string, BlackboardInstance>();

            if (logToFile)
            {
                _utilityLogger = new CsvLogger($"UtilityValues", $"{gameObject.name}/{gameObject.GetInstanceID()}");

                _logTimer = new CountdownTimer(logInterval);
                _logTimer.OnTimerStop += () =>
                {
                    var row = new List<object> { Time.time };
                    foreach (var agentGoal in _goals)
                    {
                        if (agentGoal == null) return;
                        row.Add(agentGoal.Consideration.Evaluate(Context));
                    }
                    _utilityLogger.WriteRow(row.ToArray());
                    _logTimer.Start();
                };
                _logTimer.Start();
            }

            _statsComponent.OnEffectAdded += effect =>
            {
                var builder = ThoughtGenerator.Builder()
                    .HasKey(effect.key ?? nothingKey)
                    .ForEffect(effect)
                    .WithDescription(_currentAction.Name ?? "")
                    .WithMoodChange(effect.GetTotalRateChange())
                    .AsType(ThoughtType.Effect);
                _thoughtsComponent?.AddThought(builder);
            };

            _agentFamiliarityTimer = new CountdownTimer(1f);
            _agentFamiliarityTimer.Start();
            _agentFamiliarityTimer.OnTimerStop += () =>
            {
                foreach (var knownAgent in Context.agentSensor.GetAllFoundItems())
                    _relationshipComponent?.IncreaseFamiliarity(knownAgent.EntityName, Time.deltaTime);
                _agentFamiliarityTimer.Start();
            };
        }

        private void Update()
        {
            if (!_initialised || _goals == null || _actions == null) return;

            _logTimer?.Tick(Time.deltaTime);
            _agentFamiliarityTimer.Tick(Time.deltaTime);

            if (_currentAction == null)
            {
                CalculatePlan();
                if (ActionPlan != null && ActionPlan.Actions.Count > 0)
                {
                    _movement.Stop();
                    _currentGoal = ActionPlan.AgentGoal;
                    _currentAction = ActionPlan.Actions.Pop();
                    EvaluatePreconditions();
                }
            }

            if (_currentAction == null) return;

            if (_currentAction.ReservationId != Guid.Empty)
                if (!ReservationManager.Instance.IsValid(_currentAction.ReservationId))
                {
                    Debug.LogWarning("Reservation invalid, replanning");
                    ClearCurrentPlan();
                    return;
                }

            _currentAction.Update(Time.deltaTime);
            if (!_currentAction.Complete) return;

            var effect = _currentAction.Effects.First();
            var builder = ThoughtGenerator.Builder()
                .HasKey(effect.Name)
                .WithDescription(_currentAction.Name)
                .AsType(ThoughtType.Action);
            
            var traitsList = _traitsComponent?.GetAllTraitsKeys().ToList() ?? new List<StringKey>();
            if (traitsList.Count > 0)
                builder.WithTraits(traitsList);

            if (_currentAction.CompletionEffects is { Length: > 0 })
            {
                float totalRate = 0;
                foreach (var statusEffect in _currentAction.CompletionEffects)
                {
                    if (statusEffect.type == EffectTriggerType.Timed)
                        statusEffect.effect.SetDuration(statusEffect.duration);
                    _statsComponent.ApplyEffect(statusEffect.effect);
                    totalRate += statusEffect.effect.GetTotalRateChange();
                }
                builder.WithMoodChange(totalRate);
            }

            // ── EXPERIMENT: Toggle 2 — relationship effects ──────────────
            if (_currentAction.RelationshipEffects is { Length: > 0 } && RelationshipEffectsEnabled)
            {
                var target = Context.GetData<GoapAgent>("social_target");
                if (target != null)
                {
                    foreach (var relEffect in _currentAction.RelationshipEffects)
                    {
                        _relationshipComponent?.ModifyOpinion(target.EntityName, relEffect.opinionDelta);
                        _relationshipComponent?.ModifyFamiliarity(target.EntityName, relEffect.familiarityDelta);
                    }

                    var targetRelationships = target.GetComponent<RelationshipComponent>();
                    var targetThoughts = target.GetComponent<ThoughtsComponent>();

                    if (targetRelationships != null)
                    {
                        foreach (var relEffect in _currentAction.RelationshipEffects)
                        {
                            float reciprocalOpinion = relEffect.opinionDelta * 0.8f;
                            float reciprocalFamiliarity = Mathf.Abs(relEffect.familiarityDelta);
                            targetRelationships.ModifyOpinion(EntityName, reciprocalOpinion);
                            targetRelationships.ModifyFamiliarity(EntityName, reciprocalFamiliarity);
                        }

                        if (targetThoughts != null && _currentAction.ProduceThoughts)
                        {
                            bool isArgument = _currentAction.Name.Contains("Argue");
                            float moodImpact = _currentAction.RelationshipEffects[0].opinionDelta * 0.5f;
                            var targetThoughtBuilder = ThoughtGenerator.Builder()
                                .AsType(ThoughtType.Social)
                                .WithMoodChange(moodImpact)
                                .WithDescription($"{EntityName} {(isArgument ? "argued with" : "cooperated with")} me");
                            targetThoughts.AddThought(targetThoughtBuilder);
                        }
                    }
                }
            }
            // ──────────────────────────────────────────────────────────────
            
            if (_currentAction.ProduceThoughts)
                _thoughtsComponent?.AddThought(builder);

            if (_currentAction.Name == "StealFood")
                BroadcastStealingObservation();

            _currentAction.Stop();

            var nextAction = ActionPlan?.Actions.Count > 0 ? ActionPlan.Actions.Peek() : null;
            if (nextAction != null && nextAction?.RequiredObjectType == _currentAction.RequiredObjectType)
                nextAction.ReservationId = _currentAction.ReservationId;

            var shouldRelease = nextAction == null || nextAction.ReservationId == Guid.Empty;
            if (shouldRelease && _currentAction.ReservationId != Guid.Empty)
            {
                var smartObject = ReservationManager.Instance.GetReservedObject(_currentAction.ReservationId);
                if (smartObject != null && smartObject.gameObject)
                {
                    smartObject.OnActionComplete(_currentAction.Name, this);
                    ReservationManager.Instance.Release(_currentAction.ReservationId);
                }
                else
                {
                    ReservationManager.Instance.Release(_currentAction.ReservationId);
                }
            }

            if (ActionPlan?.Actions.Count == 0)
            {
                _currentGoal.LastCompletedTime = Time.time;
                _lastGoal = _currentGoal;
                _currentGoal = null;
                _currentAction = null;
            }
            else
            {
                _currentAction = ActionPlan?.Actions.Pop();
                EvaluatePreconditions();
            }
        }
        
        private void OnEnable()
        {
            if (Context?.smartObjectSensor != null)
            {
                Context.smartObjectSensor.OnObjectDiscovered += HandleObjectDiscovered;
                Context.smartObjectSensor.OnObjectLost += HandleObjectLost;
            }
            if (Context?.agentSensor != null)
            {
                Context.agentSensor.OnAgentDiscovered += HandleAgentDiscovered;
                Context.agentSensor.OnAgentLost += HandleAgentLost;
            }
        }

        private void OnDisable()
        {
            OnGoapAgentDisabled?.Invoke(this);
            if (Context?.smartObjectSensor != null)
            {
                Context.smartObjectSensor.OnObjectDiscovered -= HandleObjectDiscovered;
                Context.smartObjectSensor.OnObjectLost -= HandleObjectLost;
                Context.smartObjectSensor.OnSensorInit -= Initialise;
            }
            if (Context?.agentSensor != null)
            {
                Context.agentSensor.OnAgentDiscovered -= HandleAgentDiscovered;
                Context.agentSensor.OnAgentLost -= HandleAgentLost;
            }
            ReservationManager.Instance?.ReleaseAllForAgent(this);
        }

        #endregion

        #region Init / Setup
        
        private void Initialise()
        {
            SetupBeliefs();
            SetupEffectBeliefs();
            SetupActions();
            SetupGoals();

            _beliefFactory.LogInitSummary(_entityName, _agentBeliefs.Count, _actions.Count, _goals.Count);

            // ── EXPERIMENT: Log active toggle state ──────────────────────
#if UNITY_EDITOR
            if (experimentConfig != null)
                Debug.Log($"[Experiment] {_entityName} config: {experimentConfig.GetToggleSummary()}");
#endif
            // ─────────────────────────────────────────────────────────────

            _initialised = true;
        }
        
        private void SetupBeliefs()
        {
            _beliefFactory.AddBelief(nothingKey, () => false);
            _beliefFactory.AddBelief(agentIdleKey, () => !_movement.HasPath());
            _beliefFactory.AddBelief(agentMovingKey, () => _movement.HasPath());

            _beliefFactory.AddBelief(noFoodKey, () =>
            {
                var villageData = GoapWorldRegistry.Instance?.GetWorldData();
                if (villageData != null && villageData.TryGetValue("FoodResource", out var foodRes))
                    return foodRes.GetCurrentValue() < 20f;
                return false;
            });
        }

        private void SetupEffectBeliefs()
        {
            foreach (var effectKey in actionDefinitions
                         .SelectMany(actionData => actionData.effectKeys
                             .Where(effectKey => !_agentBeliefs.ContainsKey(effectKey))))
                _beliefFactory.AddBelief(effectKey, () => true);

            foreach (var goalData in goalDefinitions
                         .Where(goalData => !_agentBeliefs.ContainsKey(goalData.desiredEffectBeliefKey)))
                _beliefFactory.AddBelief(goalData.desiredEffectBeliefKey, () => true);
        }

        private void SetupActions()
        {
            _actions = new HashSet<AgentAction>
            {
                new AgentAction.Builder("Relax")
                    .WithStrategy(new IdleStrategy(5))
                    .AddEffect(_agentBeliefs[nothingKey])
                    .DoesProducesThoughts(true)
                    .Build(),
            };

            foreach (var actionDef in actionDefinitions) CreateAction(actionDef);
        }

        private void CreateAction(AgentActionData actionDef)
        {
            try
            {
                var builder = new AgentAction.Builder(actionDef.actionName)
                    .WithCost(actionDef.priority)
                    .DoesProducesThoughts(actionDef.producesThoughts);

                var locStrategy = actionDef.locationStrategy;
                Func<Vector3> locationFunc = () => locStrategy?.GetLocation(this, _currentAction) ?? transform.position;

                IActionStrategy strategy = actionDef.strategyType switch
                {
                    EStrategyType.MOVE => new MoveStrategy(_movement, locationFunc),
                    EStrategyType.SPAWN => new SpawnStrategy(actionDef.duration, actionDef.spawnObject, locationFunc),
                    EStrategyType.IDLE => new IdleStrategy(actionDef.duration),
                    EStrategyType.WANDER => new WanderStrategy(_movement, actionDef.wanderRadius),
                    EStrategyType.SOCIAL => new SocialStrategy(actionDef, () => GetBlackboardValue(actionDef.blackboardDataSO.name)),
                    EStrategyType.CONSUME => new ConsumeStrategy(actionDef, () => GetBlackboardValue(actionDef.blackboardDataSO.name)),
                    _ => null
                };

                if (strategy != null) builder.WithStrategy(strategy);

                foreach (var key in actionDef.preconditionKeys)
                    if (_agentBeliefs.TryGetValue(key, out var belief)) builder.AddPrecondition(belief);
                    else Debug.LogWarning("No belief found for precondition " + key.name);

                foreach (var key in actionDef.effectKeys)
                    if (_agentBeliefs.TryGetValue(key, out var belief)) builder.AddEffect(belief);
                    else Debug.LogWarning("No belief found for effect " + key.name);

                if (actionDef.requiredObjectType != null)
                    builder.RequiresObjectType(actionDef.requiresReservation, actionDef.requiredObjectType);

                if (actionDef.completionEffects is { Length: > 0 })
                    builder.AddStatusEffects(actionDef.completionEffects);

                _actions.Add(builder.Build());
            }
            catch (Exception ex)
            {
                Debug.LogError(actionDef.actionName + " " + ex.Message);
            }
        }

        private void SetupGoals()
        {
            _goals = new HashSet<AgentGoal>();
            var headers = new List<string> { "Time" };

            foreach (var goalDef in goalDefinitions)
            {
                // ── EXPERIMENT: Toggle 4 — social goals filter ───────────
                if (!SocialGoalsEnabled && goalDef.goalCategory == EGoalCategory.Social)
                    continue;
                // ─────────────────────────────────────────────────────────

                if (!_agentBeliefs.TryGetValue(goalDef.desiredEffectBeliefKey, out var belief))
                {
                    Debug.LogWarning($"Belief '{goalDef.desiredEffectBeliefKey}' not found");
                    continue;
                }

                if (logToFile) headers.Add(goalDef.goalName);

                _goals.Add(new AgentGoal.Builder(goalDef.goalName, goalDef.goalCategory)
                    .WithConsideration(goalDef.consideration)
                    .WithDesiredEffect(belief)
                    .WithRequiredTrait(goalDef.requiredTrait)
                    .WithCooldown(goalDef.cooldownSeconds)
                    .Debug(goalDef.debugEvaluationLog)
                    .Build());
            }

            if (logToFile)
                _utilityLogger.WriteHeader(headers.ToArray());
        }

        #endregion

        #region Plan Calculation / Evaluation
        
        private void EvaluatePreconditions()
        {
            try
            {
                if (_currentAction.Preconditions.All(b => b.Evaluate()))
                {
                    TryReserveObject();
                    _currentAction.Start();
                }
                else
                {
                    Debug.LogWarning($"Preconditions not met for action {_currentAction.Name} - sensor doesnt know about this object");
                    ClearCurrentPlan();
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"{ex.GetType()}: {ex.Message}");
                ClearCurrentPlan();
            }
        }

        private void TryReserveObject()
        {
            if (_currentAction.RequiredReservation && _currentAction.RequiredObjectType)
            {
                if (_currentAction.ReservationId != Guid.Empty)
                {
                    var reservedObject = ReservationManager.Instance.GetReservedObject(_currentAction.ReservationId);
                    if (reservedObject && reservedObject.ObjectType == _currentAction.RequiredObjectType) return;
                }

                var reservation = ReservationManager.Instance.TryReserveClosest(
                    _currentAction.RequiredObjectType.name, transform.position, this);

                if (reservation == null) throw new Exception($"No available {_currentAction.RequiredObjectType}");
                _currentAction.ReservationId = reservation.Id;
            }

            if (_currentAction.ReservationId == Guid.Empty) return;
            var smartObject = ReservationManager.Instance.GetReservedObject(_currentAction.ReservationId);
            smartObject?.OnActionStart(_currentAction.Name, this);
        }

        private void ClearCurrentPlan()
        {
            if (ActionPlan != null)
                if (_currentAction?.ReservationId != Guid.Empty)
                    ReservationManager.Instance.Release(_currentAction.ReservationId);

            _currentAction = null;
            _currentGoal = null;
            ActionPlan = null;
        }
        
        private void CalculatePlan()
        {
            var priorityLevel = _currentGoal?.Consideration.Evaluate(Context) ?? 0;
            
            bool IsGoalAvailable(AgentGoal g)
            {
                if (Time.time - g.LastCompletedTime < g.CooldownSeconds) return false;
                if (g.RequiredTrait != null && !_traitsComponent.HasTrait(g.RequiredTrait.traitKey)) return false;
                return true;
            }

            var goalsToCheck = _currentGoal != null
                ? new HashSet<AgentGoal>(_goals.Where(g => IsGoalAvailable(g) && g.Consideration.Evaluate(Context) < priorityLevel))
                : new HashSet<AgentGoal>(_goals.Where(IsGoalAvailable));

            if (goalsToCheck.Count <= 0) return;
            
            var potentialPlan = _planner.Plan(this, _actions, goalsToCheck, _lastGoal);
            if (potentialPlan == null) return;
                
            ActionPlan = potentialPlan;

            var traitsList = _traitsComponent?.GetAllTraitsKeys().ToList() ?? new List<StringKey>();
            var builder = ThoughtGenerator.Builder()
                .HasKey(planKey)
                .WithDescription(ActionPlan.AgentGoal.Name)
                .AsType(ThoughtType.Planning)
                .WithTraits(traitsList);

            _thoughtsComponent?.AddThought(builder);
        }

        #endregion
        
        #region Smart Object Sensor
        
        private void HandleObjectDiscovered(StringKey objectType, BaseSmartObject smartObject)
        {
            if (_agentBeliefs.ContainsKey(objectType)) return;
            _beliefFactory.AddBelief(objectType, () => Context.smartObjectSensor.KnowsAboutType(objectType));
        }

        private void HandleObjectLost(StringKey objectType, BaseSmartObject smartObject) { }

        #endregion

        #region Agent Sensor
        
        private void HandleAgentDiscovered(GoapAgent agent)
        {
            Debug.Log($"Agent Found - {agent.EntityName}");
            _relationshipComponent?.TryAdd(agent.EntityName, agent);
        }
        
        private void HandleAgentLost(GoapAgent agent)
        {
            Debug.Log($"Agent lost - {agent.EntityName}");
        }

        private void HandleAgentObserved(GoapAgent agent)
        {
            if (_relationshipComponent == null) return;

            // ── EXPERIMENT: Toggle 1 — social observation ────────────────
            if (!SocialObservationEnabled) return;
            // ─────────────────────────────────────────────────────────────

            if (_currentGoal == null || _currentGoal?.Name == "KeepFatigueUp")
                return;

            _relationshipComponent.TryAdd(agent.EntityName, agent);

            var config = PolicyManager.Instance?.ObservationConfig;
            if (config == null)
            {
                Debug.LogError("No SocialObservationConfig on PolicyManager!");
                return;
            }

            float currentHour = TimeSystem.Instance?.CurrentTime ?? 0;
            var expectedCategory = PolicyManager.Instance?.GetExpectedCategory(currentHour);
            var observedGoal = agent.CurrentGoal;

            var contextResult = DetermineObservationContext(
                agent.EntityName, observedGoal, expectedCategory, config);

            // ── EXPERIMENT: Toggle 3 — trait observation bias ─────────────
            ObservationReaction reaction;
            if (TraitObservationBiasEnabled)
            {
                reaction = _traitsComponent.GetObservationReaction(contextResult.context);
            }
            else
            {
                reaction = new ObservationReaction { multiplier = 1f, bonus = 0f, hadAnyReactions = false };
            }
            // ─────────────────────────────────────────────────────────────

            float opinionDelta = contextResult.baseOpinionDelta * reaction.multiplier + reaction.bonus;

            // ── EXPERIMENT: Toggle 5 — critical event amplification ──────
            if (opinionDelta < 0 && EventManager.Instance != null && CriticalEventAmplificationEnabled)
            {
                float windowSeconds = config.criticalEventWindowHours * 3600f;
                if (EventManager.Instance.IsCriticalEventRecent(windowSeconds))
                {
                    opinionDelta *= config.criticalEventPenaltyMultiplier;
                    contextResult.thoughtDescription += " (tensions are high)";
                }
            }
            // ─────────────────────────────────────────────────────────────

            _relationshipComponent.ModifyOpinion(agent.EntityName, opinionDelta);
            _relationshipComponent.IncreaseFamiliarity(agent.EntityName, config.familiarityPerObservation);

            var builder = ThoughtGenerator.Builder()
                .HasKey(observeKey)
                .WithDescription(contextResult.thoughtDescription)
                .AsType(ThoughtType.Social)
                .WithMoodChange(opinionDelta * config.opinionToMoodRatio);

            _thoughtsComponent.AddThought(builder);
        }

        private ObservationContextResult DetermineObservationContext(
            string targetName, AgentGoal observedGoal, EGoalCategory? expectedCategory,
            Level.World.SocialObservationConfig config)
        {
            if (observedGoal?.GoalCategory == EGoalCategory.Survival)
                return new ObservationContextResult(
                    Components.Traits.EObservationContext.SurvivalBehavior,
                    config.survivalOpinion,
                    $"Saw {targetName} handling survival needs");

            if (observedGoal?.GoalCategory == expectedCategory)
                return new ObservationContextResult(
                    Components.Traits.EObservationContext.CompliantWork,
                    config.compliantWorkOpinion,
                    $"Saw {targetName} doing their job properly");

            if (expectedCategory == EGoalCategory.Work && observedGoal?.GoalCategory != EGoalCategory.Work)
                return new ObservationContextResult(
                    Components.Traits.EObservationContext.SlackingWork,
                    config.slackingWorkOpinion,
                    $"Saw {targetName} slacking off during work hours");

            return observedGoal?.GoalCategory switch
            {
                EGoalCategory.Social => new ObservationContextResult(
                    Components.Traits.EObservationContext.SocialBehavior, config.socialOpinion,
                    $"Saw {targetName} socializing"),
                
                EGoalCategory.Leisure => new ObservationContextResult(
                    Components.Traits.EObservationContext.LeisureBehavior, config.leisureOpinion,
                    $"Saw {targetName} relaxing"),
                
                EGoalCategory.Rest => new ObservationContextResult(
                    Components.Traits.EObservationContext.RestBehavior, config.restOpinion,
                    $"Saw {targetName} resting"),
                
                _ => new ObservationContextResult(
                    Components.Traits.EObservationContext.SurvivalBehavior, 0f,
                    $"Observed {targetName}")
            };
        }

        private void BroadcastStealingObservation()
        {
            // ── EXPERIMENT: Respect observation toggle for stealing too ───
            if (!SocialObservationEnabled) return;
            // ─────────────────────────────────────────────────────────────

            var config = PolicyManager.Instance?.ObservationConfig;
            if (config == null) return;

            var nearbyAgents = Context.agentSensor.GetNearbyAgents();
            if (nearbyAgents == null || nearbyAgents.Count == 0) return;

            foreach (var observer in nearbyAgents)
            {
                if (observer == this) continue;

                var observerRelationship = observer.GetComponent<RelationshipComponent>();
                var observerThoughts = observer.GetComponent<ThoughtsComponent>();
                var observerTraits = observer.GetTraitComponent();

                if (observerRelationship == null) continue;
                observerRelationship.TryAdd(EntityName, this);

                // ── EXPERIMENT: Toggle 3 — trait bias in stealing too ────
                ObservationReaction reaction;
                if (TraitObservationBiasEnabled && observerTraits != null)
                    reaction = observerTraits.GetObservationReaction(EObservationContext.Stealing);
                else
                    reaction = new ObservationReaction { multiplier = 1f, bonus = 0f };
                // ─────────────────────────────────────────────────────────

                float opinionDelta = config.stealingOpinion * reaction.multiplier + reaction.bonus;

                // ── EXPERIMENT: Toggle 5 — critical event amplification ──
                if (opinionDelta < 0 && EventManager.Instance != null && CriticalEventAmplificationEnabled)
                {
                    float windowSeconds = config.criticalEventWindowHours * 3600f;
                    if (EventManager.Instance.IsCriticalEventRecent(windowSeconds))
                        opinionDelta *= config.criticalEventPenaltyMultiplier;
                }
                // ─────────────────────────────────────────────────────────

                observerRelationship.ModifyOpinion(EntityName, opinionDelta);
                observerRelationship.IncreaseFamiliarity(EntityName, config.familiarityPerObservation);

                if (observerThoughts != null)
                {
                    var thoughtBuilder = ThoughtGenerator.Builder()
                        .HasKey(observeKey)
                        .WithDescription($"Saw {EntityName} stealing food!")
                        .AsType(ThoughtType.Social)
                        .WithMoodChange(opinionDelta * config.opinionToMoodRatio);
                    observerThoughts.AddThought(thoughtBuilder);
                }
            }
        }

        #endregion

        #region Blackboard

        public void AddToBlackboard(BlackboardInstance instance)
        {
            _blackboard[instance.GetName()] = instance;
        }

        private BlackboardInstance GetBlackboardValue(StringKey key)
        {
            return _blackboard.GetValueOrDefault(key.name);
        }

        private BlackboardInstance GetBlackboardValue(string key)
        {
            return _blackboard.GetValueOrDefault(key);
        }

        #endregion

        #region Stats 
        
        public StatsComponent GetStatsComponent() => _statsComponent;
        public HashSet<AgentGoal> GetAllGoals() => _goals;
        public IReadOnlyDictionary<StringKey, AgentBelief> GetBeliefs() => _agentBeliefs;
        
        #endregion
        
        #region Thoughts

        public ThoughtsComponent GetThoughtsComponent() => _thoughtsComponent;

        #endregion

        public TraitsComponent GetTraitComponent() => _traitsComponent;
        public string GetEntityName() => _entityName;

        public void SetAgentName(string fullName, string type)
        {
            _entityName = fullName;
            _entityType = type;
        }

        public RelationshipComponent GetRelationshipComponent() => _relationshipComponent;
    }
}