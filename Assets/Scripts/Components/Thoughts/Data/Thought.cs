using AI.Data;
using UnityEngine;

namespace Components.Thoughts.Data
{
    public enum ThoughtType
    {
        Planning,
        Action,
        Emotion,
        Social,
        Environmental,
        Effect
    }

    public class Thought
    {
        public Thought(string message, ThoughtType type, StringKey actionKey, bool longTerm = false)
        {
            Message = message;
            Type = type;
            Timestamp = Time.time;
            IsLongTerm = longTerm;
            ActionKey = actionKey;
        }

        public string Message { get; }
        public ThoughtType Type { get; }
        public float Timestamp { get; }
        public bool IsLongTerm { get; }
        public StringKey ActionKey { get; }
    }
}