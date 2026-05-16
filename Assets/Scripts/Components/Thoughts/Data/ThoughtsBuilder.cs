using System.Collections.Generic;
using AI.Data;
using Components.Blackboard.Stats.Effects;
using JetBrains.Annotations;

namespace Components.Thoughts.Data
{
    /// <summary>
    ///     Builder class for thoughts
    /// </summary>
    public class ThoughtBuilder
    {
        internal string description;
        [CanBeNull] internal StatusEffectDataSO effect;
        internal StringKey key;
        internal bool longTerm;
        internal float moodDelta;
        internal string objectName;
        internal List<StringKey> traitKeys;
        internal ThoughtType type = ThoughtType.Action;

        public ThoughtBuilder HasKey(StringKey key)
        {
            this.key = key;
            return this;
        }

        public ThoughtBuilder WithDescription(string description)
        {
            this.description = description;
            return this;
        }

        public ThoughtBuilder WithObject(string obj)
        {
            objectName = obj;
            return this;
        }

        public ThoughtBuilder AsType(ThoughtType t)
        {
            type = t;
            return this;
        }

        public ThoughtBuilder LongTerm()
        {
            longTerm = true;
            return this;
        }

        public ThoughtBuilder WithMoodChange(float delta)
        {
            moodDelta = delta;
            return this;
        }

        public ThoughtBuilder WithTraits(List<StringKey> trait)
        {
            traitKeys = trait;
            return this;
        }

        public Thought Build()
        {
            var message = ThoughtGenerator.Generate(this);
            return new Thought(message, type, key, longTerm);
        }

        public ThoughtBuilder ForEffect(StatusEffectDataSO effectName)
        {
            effect = effectName;
            return this;
        }
    }
}