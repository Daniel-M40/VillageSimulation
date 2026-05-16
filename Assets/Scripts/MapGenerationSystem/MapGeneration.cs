using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using JetBrains.Annotations;
using Level;
using Level.World;
using Logger;
using MapGenerationSystem.Data;
using SmartObjects;
using SmartObjects.Behaviours;
using UI_Toolkit.LoadingScreen;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using Debug = UnityEngine.Debug;
using Random = UnityEngine.Random;

namespace MapGenerationSystem
{
    public enum EBiomeType
    {
        Forest,
        Desert,
        Snow,
        Water,
        Plains,
        OutOfBounds  // returned when queried position is outside the tilemap
    }

    public class MapGeneration : MonoBehaviour
    {
        [Header("UI")] [SerializeField] private LoadingScreenUI loadingScreenUI;
        
        [SerializeField] WorldGenerationPresets presets;
        [SerializeField] private BiomeThresholds biomeThresholds;
        [SerializeField] private GenerationSettings generationSettings;

        [Header("Resource Configuration")] 
        [SerializeField] private GameObject resourceSmartObject;

        [SerializeField] private string resourceContainerName = "Resources";

        [Header("Village Configuration")] 
        [SerializeField] private VillageSmartObject villageSmartObject;

        [SerializeField] private string villagerContainerName = "Villages";

        [Header("Animal Configuration")]
        [SerializeField] private List<GameObject> plainsAnimalPrefabs;
        [SerializeField] private List<GameObject> waterAnimalPrefabs;
        
        [Header("World Tilemap")] [SerializeField]
        private Tilemap worldTilemap;

        [SerializeField] private AutoTile forestTile;
        [SerializeField] private AutoTile plainsTile;
        [SerializeField] private TileBase desertTile;
        [SerializeField] private AutoTile snowTile;
        [SerializeField] private AutoTile waterTile;

        [Header("Performance Profiling")] 
        [SerializeField] private bool measuringPerformance = false;
        
    #if UNITY_EDITOR
        [Header("Experiment (Editor Only)")]
        [Tooltip("Optional — overrides seed from GameConfigManager when assigned and seed > 0")]
        [SerializeField] private ExperimentConfig experimentConfig;
    #endif
        
        private EBiomeType[,] _biomeTypeMap;

        //empty objects - just for hierarchy purposes
        private GameObject _resourceContainer;

        //TODO: MOVE TO MANAGER
        private readonly List<GameObject> _resourceList = new();
        private GameObject _villageContainer;
        private readonly List<VillageSmartObject> _villageList = new();
        private GameObject _animalContainer;
        private readonly List<GameObject> _animalList = new();
        public Action OnMapGeneratedFinished;

        //send progress as a float 0 - 1 and a message to show in the UI
        public Action<float, string> OnMapGeneratedProgress;

        //Events
        public Action OnMapGeneratedStart;

        [Header("Fallback if config fails")]
        [SerializeField] private SceneField mainMenuScene;
        
        /// <summary>
        ///     Singleton
        /// </summary>
        [CanBeNull]
        public static MapGeneration Instance { get; private set; }

        
        #region Lifecycle

        private void Awake()
        {
            Instance = Instance ?? this;

            if (Instance != this) DestroyImmediate(gameObject);

            //allow to enable / disable the debug logger in the editor
            Debug.unityLogger.logEnabled = !measuringPerformance;
            
            //completely disable the logged for map gen in the release build
            #if !UNITY_EDITOR
            Debug.unityLogger.logEnabled = false;
            #endif
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        private void Start()
        {
            //check if tilemap was provided
            if (worldTilemap == null)
            {
                Debug.LogError($"{nameof(MapGeneration)}: {nameof(worldTilemap)} is null");
                return;
            }

            //check if any smart object are null
            if (villageSmartObject == null)
            {
                Debug.LogError($"{nameof(MapGeneration)}: {nameof(villageSmartObject)} is null");
                return;
            }

            if (resourceSmartObject == null)
            {
                Debug.LogError($"{nameof(MapGeneration)}: {nameof(resourceSmartObject)} is null");
                return;
            }

            _villageContainer = new GameObject(villagerContainerName);
            _resourceContainer = new GameObject(resourceContainerName);

            //get generationSettings.seed from game config
            if (GameConfigManager.Instance != null)
            {
                //check if current world name has been set otherwise send the user back to the menu
                if (!string.IsNullOrEmpty(GameConfigManager.Instance.GetCurrentWorldName()))
                {
                    var gameConfig = GameConfigManager.Instance.GetGameConfig();

                    generationSettings.seed = gameConfig.seed;
                    
                    // MAP SIZE
                    generationSettings.mapSize = gameConfig.worldSize switch
                    {
                        WorldSize.Small => presets.smallSize,
                        WorldSize.Medium => presets.mediumSize,
                        WorldSize.Large => presets.largeSize,
                        _ => throw new ArgumentOutOfRangeException()
                    };

                    // BIOME
                    if (gameConfig.biome == BiomeType.Desert)
                    {
                        biomeThresholds.desertTemperatureMin = presets.desertTempMin;
                        biomeThresholds.desertMoistureMax = presets.desertMoistureMax;
                        biomeThresholds.waterMoisture = presets.desertWaterThreshold;
                    }
                    else if (gameConfig.biome == BiomeType.Snow)
                    {
                        biomeThresholds.snowTemperature = presets.snowTempMax;
                        biomeThresholds.waterMoisture = presets.snowWaterThreshold;
                    }

                    // PLAIN BIOME RESOURCES
                    generationSettings.plainsResourceSpace = gameConfig.resourceAbundance switch
                    {
                        ResourceAbundance.Scarce => presets.plainsResourceScarce,
                        ResourceAbundance.Normal => presets.plainsResourceNormal,
                        ResourceAbundance.Abundant => presets.plainsResourceAbundant,
                        _ => generationSettings.plainsResourceSpace
                    };

                    // FOREST BIOME RESOURCES
                    generationSettings.forestResourceSpace = gameConfig.resourceAbundance switch
                    {
                        ResourceAbundance.Scarce => presets.forestResourceScarce,
                        ResourceAbundance.Normal => presets.forestResourceNormal,
                        ResourceAbundance.Abundant => presets.forestResourceAbundant,
                        _ => generationSettings.forestResourceSpace
                    };

                    // VILLAGE RADIUS SPACE
                    generationSettings.villageSpace = gameConfig.villageDensity switch
                    {
                        VillageDensity.Low => presets.villageLow,
                        VillageDensity.Medium => presets.villageMedium,
                        VillageDensity.High => presets.villageHigh,
                        _ => generationSettings.villageSpace
                    };
                    
                    villageSmartObject.SetVillageAmount(gameConfig.amountVillagersPerVillager);
                }
                else
                {
                    Debug.LogError($"{nameof(GameConfigManager)}: {nameof(GameConfigManager.Instance.GetCurrentWorldName)} is null");
                    SceneManager.LoadScene(mainMenuScene);
                }
            }
#if !UNITY_EDITOR
            else
            {
                // we are in production code
                // if the config hasn't loaded and for whatever reason
                // we still have a seed in the generation settings SO
                // clear it
                generationSettings.seed = 0;
            }
#endif
            
#if UNITY_EDITOR
            if (experimentConfig != null && experimentConfig.seed > 0)
            {
                generationSettings.seed = experimentConfig.seed;
                Debug.Log($"[Experiment] Seed overridden to {experimentConfig.seed}");
            }
#endif
            
            //generationSettings.seed hasnt been provided, randomly generate one
            if (generationSettings.seed == 0) GenerateSeed();
            
            StartCoroutine(GenerateWorld());
        }

        // Update is called once per frame
        private void Update()
        {
#if UNITY_EDITOR
            //TODO: TEMP CODE TO JUST QUICKLY REFRESH THE SCENE
            if (Keyboard.current.rKey.wasPressedThisFrame)
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
#endif
        }

        /// <summary>
        ///     Clear out the pseudo-singleton
        /// </summary>
        private void OnDestroy()
        {
            Instance = Instance == this ? null : Instance;
        }

        #endregion

        private IEnumerator GenerateWorld()
        {
            var sw = new Stopwatch();

            loadingScreenUI?.SetSeed(generationSettings.seed);

            // Show loading screen
            OnMapGeneratedStart?.Invoke();

            // Phase 1: Generate terrain
            sw.Restart();
            yield return StartCoroutine(GenerateMap());
            var terrainMs = sw.ElapsedMilliseconds;
            
            // Phase 2: Generate resources
            sw.Restart();
            yield return StartCoroutine(GenerateResources());
            var resourceMs = sw.ElapsedMilliseconds;

            // Phase 3: Generate villages
            sw.Restart();
            yield return StartCoroutine(GenerateVillages());
            var villageMs = sw.ElapsedMilliseconds;
            
            // Phase 4: Generate animals
            sw.Restart();
            yield return StartCoroutine(GenerateAnimals());
            var animalMs = sw.ElapsedMilliseconds;

            long totalMs = terrainMs + resourceMs + villageMs + animalMs;
            Debug.Log($"MAP GEN TIME IN MS {totalMs}");
            
            var logger = new CsvLogger($"procgen_perf_{DateTime.Now:HHmmss}", "Performance");
            logger.WriteHeader("Seed", "MapSize", "Terrain_ms", "Resources_ms", "Villages_ms", "Animals_ms", "Total_ms");
            logger.WriteRow(generationSettings.seed, $"{generationSettings.mapSize.x}x{generationSettings.mapSize.y}",
                terrainMs, villageMs, villageMs, animalMs, totalMs);
            
            // Hide loading screen
            loadingScreenUI?.LoadingComplete();
            yield return new WaitForSeconds(0.5f);
        }

        #region Seed Generation

        private void GenerateSeed()
        {
            generationSettings.seed = Random.Range(0, 9999);
            Debug.Log($"generationSettings.seed: {generationSettings.seed}");

            //save generationSettings.seed in config
            GameConfigManager.Instance.GetGameConfig().seed = generationSettings.seed;
        }

        #endregion

        #region Noise Generation

        private float GenerateNoise(int x, int y, NoiseLayerSettings settings)
        {
            var amplitude = 1f;
            var frequency = 1f;
            var noiseValue = 0f;
            var maxValue = 0f;

            for (var i = 0; i < settings.octaves; i++)
            {
                var sampleX = (x + generationSettings.seed + settings.offset) / settings.scale * frequency;
                var sampleY = (y + generationSettings.seed) / settings.scale * frequency;

                noiseValue += Mathf.PerlinNoise(sampleX, sampleY) * amplitude;
                maxValue += amplitude;

                amplitude *= 0.5f;
                frequency *= 2f;
            }

            return noiseValue / maxValue;
        }

        #endregion

        private IEnumerator GenerateMap()
        {
            _biomeTypeMap = new EBiomeType[generationSettings.mapSize.x, generationSettings.mapSize.y];
    
            var width = generationSettings.mapSize.x;
            var height = generationSettings.mapSize.y;
            var positions = new Vector3Int[width * height];
            var tiles = new TileBase[width * height];

            for (var x = 0; x < width; x++)
            {
                for (var y = 0; y < height; y++)
                {
                    var temp = GenerateNoise(x, y, generationSettings.temperatureSettings);
                    var moisture = GenerateNoise(x, y, generationSettings.moistureSettings);
                    var type = GetBiome(x, y, temp, moisture);

                    _biomeTypeMap[x, y] = type;
            
                    var index = x * height + y;
                    positions[index] = new Vector3Int(x, y, 0);
                    tiles[index] = GetWorldTile(type);
                }

                if (x % 10 == 0)
                {
                    loadingScreenUI?.UpdateProgress(x / (float)width * 0.4f, "Generating terrain...");
                    yield return null;
                }
            }

            // Single batch call instead of per-tile SetTile
            worldTilemap.SetTiles(positions, tiles);

            loadingScreenUI?.UpdateProgress(0.4f, "Terrain complete!");
            yield return new WaitForSeconds(0.2f);
        }

        private IEnumerator SpawnResourcesWithSamples(List<Vector2> samples, EBiomeType type, float progressStart, float progressEnd)
        {
            int spawned = 0;
            foreach (var point in samples)
            {
                int x = (int)point.x;
                int y = (int)point.y;

                if (_biomeTypeMap[x, y] == type)
                {
                    SpawnResource(x, y);
                    spawned++;
            
                    // Yield every 50 spawns to avoid frame spikes
                    if (spawned % 50 == 0)
                    {
                        loadingScreenUI?.UpdateProgress(
                            Mathf.Lerp(progressStart, progressEnd, spawned / (float)samples.Count), 
                            "Spawning resources...");
                        yield return null;
                    }
                }
            }
        }

        private IEnumerator GenerateResources()
        {
            Random.InitState(generationSettings.seed);
            var forestSamples = PoissonDiscSampling.GeneratePoints(generationSettings.forestResourceSpace, generationSettings.mapSize);
            Random.InitState(generationSettings.seed);
            var plainsSamples = PoissonDiscSampling.GeneratePoints(generationSettings.plainsResourceSpace, generationSettings.mapSize);
            yield return null;

            yield return StartCoroutine(SpawnResourcesWithSamples(forestSamples, EBiomeType.Forest, 0.5f, 0.6f));
            yield return StartCoroutine(SpawnResourcesWithSamples(plainsSamples, EBiomeType.Plains, 0.6f, 0.7f));
            yield return StartCoroutine(SpawnResourcesWithSamples(plainsSamples, EBiomeType.Snow, 0.7f, 0.8f));

            loadingScreenUI?.UpdateProgress(0.8f, "Resources complete!");
            yield return new WaitForSeconds(0.2f);
        }

        private IEnumerator GenerateVillages()
        {
            
            // Plains resources  
            Random.InitState(generationSettings.seed);
            var villageSamples = PoissonDiscSampling.GeneratePoints(generationSettings.villageSpace, generationSettings.mapSize);
            yield return null;
            
            int processed = 0;
            foreach (var point in villageSamples)
            {
                int x = (int)point.x;
                int y = (int)point.y;

                if (_biomeTypeMap[x, y] == EBiomeType.Plains || _biomeTypeMap[x, y] == EBiomeType.Snow || _biomeTypeMap[x, y] == EBiomeType.Desert)
                {
                    SpawnVillage(x, y);
                }
                
                processed++;
                
                // yield every 1000 samples
                if (processed % 1000 != 0) continue;
                
                loadingScreenUI?.UpdateProgress(0.7f + (processed / (float)villageSamples.Count * 0.15f), "Spawning villages...");
                yield return null;
            }

            loadingScreenUI?.UpdateProgress(0.85f, "Villages complete!");
            yield return new WaitForSeconds(0.2f);
        }

        private Vector3Int GetTileAtPosition(Vector3 worldPosition)
        {
            return worldTilemap.WorldToCell(worldPosition);
        }

        private bool InRangeOfTileMap(int x, int y)
        {
            // Get tilemap bounds
            var bounds = worldTilemap.cellBounds;

            // Offset from tilemap origin
            x = x - bounds.xMin;
            y = y - bounds.yMin;

            // Bounds check
            if (x < 0 || x >= _biomeTypeMap.GetLength(0) ||
                y < 0 || y >= _biomeTypeMap.GetLength(1))
                return false;

            return true;
        }

        public bool IsInBounds(Vector3 worldPosition)
        {
            var tilePos = GetTileAtPosition(worldPosition);
            return InRangeOfTileMap(tilePos.x, tilePos.y);
        }

        public EBiomeType GetBiomeAtWorldPosition(Vector3 worldPosition)
        {
            if (_biomeTypeMap == null) return EBiomeType.OutOfBounds;

            var tilePos = GetTileAtPosition(worldPosition);

            if (!InRangeOfTileMap(tilePos.x, tilePos.y))
                return EBiomeType.OutOfBounds;

            // Get tilemap bounds
            var bounds = worldTilemap.cellBounds;

            // Offset from tilemap origin
            var x = tilePos.x - bounds.xMin;
            var y = tilePos.y - bounds.yMin;

            return _biomeTypeMap[x, y];
        }

        public List<EBiomeType> GetVisibleTiles(Vector3 minPosition, Vector3 maxPosition)
        {
            var tileList = new List<EBiomeType>();

            // Convert to tile coordinates
            var minTile = worldTilemap.WorldToCell(minPosition);
            var maxTile = worldTilemap.WorldToCell(maxPosition);

            // Get all tiles in visible area
            for (var x = minTile.x; x <= maxTile.x; x++)
            for (var y = minTile.y; y <= maxTile.y; y++)
            {
                var tilePos = new Vector3Int(x, y, 0);

                if (worldTilemap.HasTile(tilePos))
                {
                    // Bounds check — skip tiles outside the biome map
                    if (!InRangeOfTileMap(tilePos.x, tilePos.y))
                        continue;

                    // Get tilemap bounds
                    var bounds = worldTilemap.cellBounds;

                    // Offset from tilemap origin
                    var resultX = tilePos.x - bounds.xMin;
                    var resultY = tilePos.y - bounds.yMin;

                    tileList.Add(_biomeTypeMap[resultX, resultY]);
                }
            }

            return tileList;
        }

        
        #region Tilemap Placement

        private TileBase GetWorldTile(EBiomeType biome)
        {
            return biome switch
            {
                EBiomeType.Plains => plainsTile,
                EBiomeType.Forest => forestTile,
                EBiomeType.Desert => desertTile,
                EBiomeType.Snow => snowTile,
                EBiomeType.Water => waterTile,
                _ => plainsTile
            };
        }

        private void PlaceWorldTile(int x, int y, EBiomeType type)
        {
            var pos = new Vector3Int(x, y, 0);
            var tile = GetWorldTile(type);

            if (tile) worldTilemap.SetTile(pos, tile);
        }

        private EBiomeType GetBiome(int x, int y, float temperature, float moisture)
        {
            // Apply latitude gradient (north = colder)
            var latitudeFactor = y / (float)generationSettings.mapSize.y * biomeThresholds.latitudeGradient;
            temperature -= latitudeFactor;

            if (moisture > biomeThresholds.waterMoisture) return EBiomeType.Water;
            if (temperature < biomeThresholds.snowTemperature) return EBiomeType.Snow;
            if (temperature > biomeThresholds.desertTemperatureMin &&
                moisture < biomeThresholds.desertMoistureMax) return EBiomeType.Desert;
            if (moisture < biomeThresholds.plainsMoistureMax) return EBiomeType.Plains;
            return EBiomeType.Forest;
        }

        #endregion

        #region Spawn Smart Objects

        private void SpawnResource(int x, int y)
        {
            //Create game object
            var worldPos = worldTilemap.CellToWorld(new Vector3Int(x, y, 0));

            var treeObj = Instantiate(resourceSmartObject,
                worldPos, Quaternion.identity, _resourceContainer.transform);

            // get the tree smart object behaviour and set state to FULLY GROWN
            var treeSmartObject = treeObj.GetComponent<GrowthCycleBehaviour>();
            treeSmartObject?.SetState(ETreeState.FULLY_GROWN);
            
            _resourceList.Add(treeObj);
        
        }

        private void SpawnVillage(int x, int y)
        {
            //Create game object
            var worldPos = worldTilemap.CellToWorld(new Vector3Int(x, y, 0));

            var village = Instantiate(villageSmartObject, worldPos,
                Quaternion.identity, _villageContainer.transform);

            _villageList.Add(village);

        }

        private void SpawnAnimal(int x, int y, List<GameObject> animalGameObjects)
        {
            var worldPos = worldTilemap.CellToWorld(new Vector3Int(x, y, 0));
            var animalPrefab = animalGameObjects[Random.Range(0, animalGameObjects.Count)];
            
            _animalList.Add(Instantiate(animalPrefab, worldPos, Quaternion.identity));
        }

        #endregion

        #region Animal Generation

        private IEnumerator GenerateAnimals()
        {
            if (plainsAnimalPrefabs == null && plainsAnimalPrefabs?.Count > 0)
            {
                Debug.LogWarning($"[{nameof(MapGeneration)}] animalPrefab is not assigned — skipping animal generation.");
                yield break;
            }

            // Offset seed by 1 so animal distribution differs from resources/villages
            Random.InitState(generationSettings.seed + 1);
            var plainsAnimalSamples = PoissonDiscSampling.GeneratePoints(generationSettings.plainsAnimalSpace, generationSettings.mapSize);
            
            Random.InitState(generationSettings.seed + 2);
            var waterAnimalSamples = PoissonDiscSampling.GeneratePoints(generationSettings.waterAnimalSpace, generationSettings.mapSize);
            yield return null;

            loadingScreenUI?.UpdateProgress(0.85f, "Spawning animals...");

            // In GenerateAnimals, replace the foreach with:
            int spawned = 0;
            foreach (var point in plainsAnimalSamples)
            {
                int x = (int)point.x;
                int y = (int)point.y;

                if (_biomeTypeMap[x, y] is EBiomeType.Forest or EBiomeType.Plains)
                {
                    SpawnAnimal(x, y, plainsAnimalPrefabs);
                    spawned++;
        
                    if (spawned % 50 == 0)
                        yield return null;
                }
            }
            
            
            foreach (var point in waterAnimalSamples)
            {
                int x = (int)point.x;
                int y = (int)point.y;

                if (_biomeTypeMap[x, y] is EBiomeType.Water)
                {
                    SpawnAnimal(x, y, waterAnimalPrefabs);
                    spawned++;
        
                    if (spawned % 50 == 0)
                        yield return null;
                }
            }

            loadingScreenUI?.UpdateProgress(0.95f, "Animals spawned!");
            yield return new WaitForSeconds(0.1f);
        }

        #endregion
    }
}