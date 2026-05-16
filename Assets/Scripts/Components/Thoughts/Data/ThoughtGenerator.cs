using UnityEngine;

namespace Components.Thoughts.Data
{
    /// <summary>
    ///     Main generator for thoughts
    ///     Controls the initialistion of the Thoughts DB and Builder
    /// </summary>
    public static class ThoughtGenerator
    {
        private static ThoughtDatabase database;

        public static void Initialise(ThoughtDatabase db)
        {
            database = db;
            database.Initialise();
        }

        public static ThoughtBuilder Builder()
        {
            return new ThoughtBuilder();
        }

        public static string Generate(ThoughtBuilder builder)
        {
            var template = database.GetTemplate(builder.key);
            var messages = builder.moodDelta >= 0 ? template.positiveMessages : template.negativeMessages;
            var message = messages[Random.Range(0, messages.Length)];

            var result = "";

            if (!string.IsNullOrEmpty(builder.effect?.name))
            {
                //if we have a duration then display this in the message
                var duration = builder.effect.GetDuration();
                var durationStr = duration > 0 ? $"for {duration} seconds" : "";

                result = $"{message} - Gained {builder.effect.name} effect {durationStr} ({builder.description})";
            }
            else
            {
                result = $"{message} {builder.objectName} ({builder.description})";
            }

            if (builder.traitKeys == null) return result;

            var suffix = database.GetTraitSuffixes(builder.traitKeys, builder.key);
            if (!string.IsNullOrEmpty(suffix)) result += $" - {suffix}";

            return result;
        }
    }
}