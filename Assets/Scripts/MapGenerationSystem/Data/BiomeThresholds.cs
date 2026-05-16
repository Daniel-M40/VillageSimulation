using UnityEngine;

namespace MapGenerationSystem.Data
{
    [CreateAssetMenu(menuName = "Map Generation/Biome Thresholds")]
    public class BiomeThresholds : ScriptableObject
    {
        [Range(0.1f, 1.0f)] public float waterMoisture = 0.65f;
        [Range(0.1f, 1.0f)] public float snowTemperature = 0.25f;
        [Range(0.1f, 1.0f)] public float desertTemperatureMin = 0.65f;
        [Range(0.1f, 1.0f)] public float desertMoistureMax = 0.3f;
        [Range(0.1f, 1.0f)] public float plainsMoistureMax = 0.4f;
        [Range(0.1f, 1.0f)] public float latitudeGradient = 0.3f;
    }
}