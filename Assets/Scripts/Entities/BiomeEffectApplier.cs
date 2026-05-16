using Components.Blackboard.Stats;
using Components.Blackboard.Stats.Biome;
using Entities.Villager;
using MapGenerationSystem;
using UnityEngine;

namespace Entities
{
    /// <summary>
    /// Modifies stat decay rates based on the biome the villager is currently standing on.
    /// </summary>
    [RequireComponent(typeof(StatsComponent))]
    public class BiomeEffectApplier : MonoBehaviour
    {
        [SerializeField] private BiomeEffectConfig biomeEffectConfig;

        [Tooltip("How often (in seconds) to check the biome and update decay rates.")]
        [SerializeField] private float checkInterval = 2f;

        private StatsComponent _statsComponent;
        private EBiomeType _currentBiome = EBiomeType.OutOfBounds;
        private float _nextCheckTime;

        /// <summary>
        /// Stores the original base decay rates so we can restore them
        /// when the villager moves to a different biome.
        /// </summary>
        private readonly System.Collections.Generic.Dictionary<string, float> _baseDecayRates = new();

        public EBiomeType CurrentBiome => _currentBiome;

        private void Start()
        {
            _statsComponent = GetComponent<StatsComponent>();

            if (biomeEffectConfig == null)
            {
                Debug.LogWarning($"[{nameof(BiomeEffectApplier)}] No BiomeEffectConfig assigned on {gameObject.name}");
                enabled = false;
                return;
            }

            if (_statsComponent == null)
            {
                Debug.LogWarning($"[{nameof(BiomeEffectApplier)}] No StatsComponent found on {gameObject.name}");
                enabled = false;
                return;
            }

            // Cache the original base decay rates from each stat
            foreach (var kvp in _statsComponent.GetAllValues())
            {
                if (kvp.Value is StatInstance stat)
                    _baseDecayRates[kvp.Key] = stat.GetDecreaseRate();
            }
        }

        private void FixedUpdate()
        {
            if (Time.time < _nextCheckTime) return;
            _nextCheckTime = Time.time + checkInterval;

            if (MapGeneration.Instance == null) return;

            var biome = MapGeneration.Instance.GetBiomeAtWorldPosition(transform.position);

            // Only recalculate if biome has changed
            if (biome == _currentBiome) return;
            _currentBiome = biome;

            ApplyBiomeModifiers();
        }

        private void ApplyBiomeModifiers()
        {
            Debug.Log($"[BiomeEffect] {gameObject.name} entered {_currentBiome}, applying multipliers");
            
            foreach (var kvp in _statsComponent.GetAllValues())
            {
                if (kvp.Value is not StatInstance stat) continue;
                if (!_baseDecayRates.TryGetValue(kvp.Key, out var baseRate)) continue;

                float multiplier = biomeEffectConfig.GetMultiplier(_currentBiome, kvp.Key);
                stat.decreaseRate = baseRate * multiplier;
            }
        }
    }
}