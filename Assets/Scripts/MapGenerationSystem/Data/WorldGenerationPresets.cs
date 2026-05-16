using System;
using UnityEngine;

namespace MapGenerationSystem.Data
{
    [CreateAssetMenu(menuName = "Map Generation/World Presets")]
    public class WorldGenerationPresets : ScriptableObject
    {
        [Header("World Sizes")]
        public Vector2Int smallSize = new(300, 300);
        public Vector2Int mediumSize = new(500, 500);
        public Vector2Int largeSize = new(700, 700);
    
        [Header("Desert Biome")]
        public float desertTempMin = 0.35f;
        public float desertMoistureMax = 0.55f;
        public float desertWaterThreshold = 0.75f;
    
        [Header("Snow Biome")]
        public float snowTempMax = 0.4f;
        public float snowWaterThreshold = 0.6f;
    
        [Header("Resource Abundance - Plains")]
        public float plainsResourceScarce = 100f;
        public float plainsResourceNormal = 50f;
        public float plainsResourceAbundant = 35f;
    
        [Header("Resource Abundance - Forest")]
        public float forestResourceScarce = 20f;
        public float forestResourceNormal = 8f;
        public float forestResourceAbundant = 4f;
    
        [Header("Village Density")]
        public float villageLow = 300f;
        public float villageMedium = 280f;
        public float villageHigh = 150f;
    }
}