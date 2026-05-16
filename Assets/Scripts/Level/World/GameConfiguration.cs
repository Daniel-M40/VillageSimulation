using System;
using UnityEngine;

namespace Level
{
    // Enums
    public enum WorldSize
    {
        Small,
        Medium,
        Large
    }

    public enum BiomeType
    {
        Temperate,
        Desert,
        Snow
    }

    public enum ResourceAbundance
    {
        Scarce,
        Normal,
        Abundant
    }

    public enum VillageDensity
    {
        Low,
        Medium,
        High
    }

    [Serializable]
    public class GameConfiguration
    {
        public string worldName;
        public WorldSize worldSize;
        public BiomeType biome;
        public ResourceAbundance resourceAbundance;
        public int amountVillagersPerVillager;
        public int totalPopulationAmount;
        public VillageDensity villageDensity;
        public int seed;
        public int currentDay;
        public int currentMonth;
        public int currentYear;
    }

    [Serializable]
    public class GameSaveData
    {
        public string worldName;
        public string createdDate;
        public string lastModifiedDate;
        public float playTimeSeconds;
        public GameConfiguration saveData;
    }

    [Serializable]
    public class WorldMetadata
    {
        public string worldName;
        public string createdDate;
        public string lastModifiedDate;
        public float playTimeSeconds;
        public WorldSize worldSize;
        public BiomeType biome;
        public int currentPopulation;

        /// <summary>
        ///     Get formatted play time string
        /// </summary>
        public string GetFormattedPlayTime()
        {
            var hours = Mathf.FloorToInt(playTimeSeconds / 3600f);
            var minutes = Mathf.FloorToInt(playTimeSeconds % 3600f / 60f);

            if (hours > 0)
                return $"{hours}h {minutes}m";
            return $"{minutes}m";
        }
    }
}