using System.Collections.Generic;
using AI.Considerations;
using Components.Traits;
using Level.World.Level;

namespace AI
{
    public class AgentGoal
    {
        public float LastCompletedTime = float.MinValue;
        public bool ShowDebugEvaluationLog;

        private AgentGoal(string name)
        {
            Name = name;
        }

        public string Name { get; }

        //public float Priority { get; private set; }
        public Consideration Consideration { get; private set; }
        public HashSet<AgentBelief> DesiredEffects { get; } = new();
        public float CooldownSeconds { get; private set; }
        public EGoalCategory GoalCategory { get; set; }
        public TraitData RequiredTrait { get; set; }

        public class Builder
        {
            private readonly AgentGoal goal;

            public Builder(string name, EGoalCategory category)
            {
                goal = new AgentGoal(name)
                {
                    GoalCategory = category
                };
            }

            public Builder WithConsideration(Consideration consideration)
            {
                goal.Consideration = consideration;
                return this;
            }

            public Builder WithDesiredEffect(AgentBelief effect)
            {
                goal.DesiredEffects.Add(effect);
                return this;
            }
            
            public Builder WithRequiredTrait(TraitData traitData)
            {
                goal.RequiredTrait = traitData;
                return this;
            }

            public AgentGoal Build()
            {
                return goal;
            }

            public Builder WithCooldown(float seconds)
            {
                goal.CooldownSeconds = seconds;
                return this;
            }

            public Builder Debug(bool flag)
            {
                goal.ShowDebugEvaluationLog = flag;
                return this;
            }
        }
    }
}