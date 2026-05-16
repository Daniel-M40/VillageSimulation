using System;
using System.Collections.Generic;
using AI.Data;
using AI.Strategies;
using AI.Strategies.Action;
using Components.Blackboard.Stats.Effects;
using Components.Relationship;

namespace AI
{
    public class AgentAction
    {
        private IActionStrategy _strategy;

        public StatEffectTrigger[] CompletionEffects;
        public RelationshipEffectTrigger[] RelationshipEffects;
        
        private AgentAction(string name)
        {
            Name = name;
        }

        public string Name { get; }
        public float Priority { get; private set; }
        public StringKey RequiredObjectType { get; set; }
        public bool RequiredReservation { get; private set; }

        //determines whether this action should produce thoughts or not
        public bool ProduceThoughts { get; set; }

        // Assigned during planning
        public Guid ReservationId { get; set; }

        public HashSet<AgentBelief> Preconditions { get; } = new();
        public HashSet<AgentBelief> Effects { get; } = new();

        public bool Complete => _strategy.Complete;
        public bool InProgress => _strategy.InProgress;

        public void Start()
        {
            _strategy.Start();
        }

        public void Update(float deltaTime)
        {
            if (_strategy.CanPerform)
                _strategy.Update(deltaTime);

            if (!_strategy.Complete) return;

            foreach (var effect in Effects)
                effect.Evaluate();
        }

        public void Stop()
        {
            _strategy.Stop();
        }

        public AgentAction Clone(Guid reservationId)
        {
            var clone = new AgentAction(Name)
            {
                Priority = Priority,
                RequiredObjectType = RequiredObjectType,
                RequiredReservation = RequiredReservation,
                ReservationId = reservationId,
                CompletionEffects = CompletionEffects,
                RelationshipEffects = RelationshipEffects,
                ProduceThoughts = ProduceThoughts,

                // Strategy must implement Clone()
                _strategy = _strategy?.Clone()
            };

            // Shallow copy - beliefs are shared references
            foreach (var precondition in Preconditions)
                clone.Preconditions.Add(precondition);

            foreach (var effect in Effects)
                clone.Effects.Add(effect);

            return clone;
        }

        public class Builder
        {
            private readonly AgentAction _action;

            public Builder(string name)
            {
                _action = new AgentAction(name)
                {
                    Priority = 1,
                    ReservationId = Guid.Empty
                };
            }

            public Builder WithCost(float cost)
            {
                _action.Priority = cost;
                return this;
            }

            public Builder WithStrategy(IActionStrategy strategy)
            {
                _action._strategy = strategy;
                return this;
            }

            public Builder RequiresObjectType(bool requiresReservation, StringKey objectType)
            {
                _action.RequiredReservation = requiresReservation;
                _action.RequiredObjectType = objectType;
                return this;
            }

            public Builder AddPrecondition(AgentBelief precondition)
            {
                _action.Preconditions.Add(precondition);
                return this;
            }

            public Builder AddEffect(AgentBelief effect)
            {
                _action.Effects.Add(effect);
                return this;
            }

            public Builder AddStatusEffects(StatEffectTrigger[] actionDefCompletionEffects)
            {
                _action.CompletionEffects = actionDefCompletionEffects;
                return this;
            }
            
            public Builder AddRelationshipEffects(RelationshipEffectTrigger[] relationshipDefCompletionEffects)
            {
                _action.RelationshipEffects = relationshipDefCompletionEffects;
                return this;
            }

            public Builder DoesProducesThoughts(bool flag)
            {
                _action.ProduceThoughts = flag;
                return this;
            }

            public AgentAction Build()
            {
                return _action;
            }
        }
    }
}