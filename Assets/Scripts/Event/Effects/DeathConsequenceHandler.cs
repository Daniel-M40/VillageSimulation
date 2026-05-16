using AI;
using AI.Data;
using Components.Thoughts;
using Components.Thoughts.Data;
using Event.Data;
using Level.World;
using UnityEngine;

namespace Event.Effects
{
    /// <summary>
    /// When a villager dies, nearby agents observe it and receive a mood hit.
    /// Attach to the same GameObject as EventManager.
    /// </summary>
    public class DeathConsequenceHandler : MonoBehaviour
    {
        [SerializeField] private SocialObservationConfig config;

        [Tooltip("StringKey used for the death-witnessed thought (assign any key, falls back to generic template)")]
        [SerializeField] private StringKey deathWitnessedKey;

        private void Start()
        {
            if (EventManager.Instance != null)
                EventManager.Instance.OnEventFired += OnEventFired;
        }

        private void OnDestroy()
        {
            if (EventManager.Instance != null)
                EventManager.Instance.OnEventFired -= OnEventFired;
        }

        private void OnEventFired(GameEvent evt)
        {
            if (evt.TemplateId != "villager_death") return;
            if (config == null) return;

            if (!evt.Context.TryGetValue("position", out var posObj) || posObj is not Vector3 deathPos)
            {
                Debug.LogWarning("[DeathConsequenceHandler] villager_death event missing position context.");
                return;
            }

            var deadName = evt.Context.TryGetValue("name", out var nameObj) ? nameObj.ToString() : "a villager";

            var colliders = Physics2D.OverlapCircleAll(deathPos, config.deathWitnessedRadius);
            foreach (var col in colliders)
            {
                var agent = col.GetComponent<GoapAgent>();
                if (agent == null) continue;

                var thoughts = agent.GetComponent<ThoughtsComponent>();
                if (thoughts == null) continue;

                float moodHit = config.deathWitnessedMoodHit;

                // Amplify during crisis window
                if (EventManager.Instance != null)
                {
                    float windowSeconds = config.criticalEventWindowHours * 3600f;
                    if (EventManager.Instance.IsCriticalEventRecent(windowSeconds))
                    {
                        moodHit *= config.criticalEventPenaltyMultiplier;
                    }
                }

                var builder = ThoughtGenerator.Builder()
                    .HasKey(deathWitnessedKey)
                    .WithDescription($"Witnessed {deadName}'s death")
                    .AsType(ThoughtType.Social)
                    .WithMoodChange(moodHit);

                thoughts.AddThought(builder);
            }
        }
    }
}
