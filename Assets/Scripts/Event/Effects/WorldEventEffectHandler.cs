using System.Collections;
using System.Collections.Generic;
using Components.Blackboard.Stats;
using Entities.Villager;
using Event.Data;
using SmartObjects;
using SmartObjects.Behaviours;
using UnityEngine;

namespace Event.Effects
{
    /// <summary>
    /// Listens for fired events and applies temporary world/stat effects
    /// defined by WorldEventEffect ScriptableObjects.
    /// Attach to the same GameObject as EventManager or WorldEventSpawner.
    /// </summary>
    public class WorldEventEffectHandler : MonoBehaviour
    {
        [SerializeField] private List<WorldEventEffect> effects = new();

        private Dictionary<string, WorldEventEffect> _cache;
        private readonly HashSet<string> _activeEffects = new();

        private void Start()
        {
            _cache = new Dictionary<string, WorldEventEffect>();
            foreach (var effect in effects)
            {
                if (effect != null && !string.IsNullOrEmpty(effect.templateId))
                    _cache[effect.templateId] = effect;
            }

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
            if (!_cache.TryGetValue(evt.TemplateId, out var effect)) return;
            if (_activeEffects.Contains(evt.TemplateId)) return;

            _activeEffects.Add(evt.TemplateId);
            StartCoroutine(ApplyEffect(effect));
        }

        private IEnumerator ApplyEffect(WorldEventEffect effect)
        {
            // Instant resource changes
            if (effect.instantResourceChanges is { Length: > 0 })
            {
                ApplyInstantResourceChanges(effect.instantResourceChanges);
            }

            // Hunting yield modifier
            if (!Mathf.Approximately(effect.huntingRewardMultiplier, 1f))
            {
                FoodSourceBehaviour.GlobalRewardMultiplier = effect.huntingRewardMultiplier;
            }

            // Start periodic drains
            var drainCoroutines = new List<Coroutine>();
            if (effect.periodicDrains is { Length: > 0 })
            {
                foreach (var drain in effect.periodicDrains)
                {
                    drainCoroutines.Add(StartCoroutine(RunDrain(drain, effect.durationSeconds)));
                }
            }

            // Wait for duration
            if (effect.durationSeconds > 0)
            {
                yield return new WaitForSeconds(effect.durationSeconds);
            }

            // Clean up
            if (!Mathf.Approximately(effect.huntingRewardMultiplier, 1f))
            {
                FoodSourceBehaviour.GlobalRewardMultiplier = 1f;
            }

            // Drain coroutines self-terminate, but stop any stragglers
            foreach (var co in drainCoroutines)
            {
                if (co != null) StopCoroutine(co);
            }

            _activeEffects.Remove(effect.templateId);
        }

        private void ApplyInstantResourceChanges(ResourceMod[] mods)
        {
            var villages = FindObjectsByType<VillageSmartObject>(FindObjectsSortMode.None);
            foreach (var village in villages)
            {
                var data = village.GetAllValues();
                if (data == null) continue;

                foreach (var mod in mods)
                {
                    if (data.TryGetValue(mod.blackboardKey, out var entry))
                    {
                        if (mod.delta >= 0)
                            entry.Increase(mod.delta);
                        else
                            entry.Decrease(-mod.delta);
                    }
                }
            }
        }

        private IEnumerator RunDrain(DrainEffect drain, float duration)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                yield return new WaitForSeconds(drain.tickInterval);
                elapsed += drain.tickInterval;

                switch (drain.target)
                {
                    case DrainEffect.DrainTarget.VillageResource:
                        DrainVillageResource(drain.key, drain.amountPerTick);
                        break;
                    case DrainEffect.DrainTarget.VillagerStat:
                        DrainVillagerStat(drain.key, drain.amountPerTick);
                        break;
                }
            }
        }

        private void DrainVillageResource(string key, float amount)
        {
            var villages = FindObjectsByType<VillageSmartObject>(FindObjectsSortMode.None);
            foreach (var village in villages)
            {
                var data = village.GetAllValues();
                if (data != null && data.TryGetValue(key, out var entry))
                {
                    entry.Decrease(amount);
                }
            }
        }

        private void DrainVillagerStat(string key, float amount)
        {
            var villagers = FindObjectsByType<VillagerAI>(FindObjectsSortMode.None);
            foreach (var villager in villagers)
            {
                var stats = villager.GetComponent<StatsComponent>();
                stats?.Modify(key, -amount);
            }
        }
    }
}
