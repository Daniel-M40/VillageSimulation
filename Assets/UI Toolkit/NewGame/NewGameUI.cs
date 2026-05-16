using System;
using System.Collections.Generic;
using Level;
using UI_Toolkit.Components.Buttons.UI.Common.Components;
using UI_Toolkit.Enum;
using UnityEngine;
using UnityEngine.UIElements;
using Random = UnityEngine.Random;

namespace UI_Toolkit.NewGame
{
    public class NewGameUI : MonoBehaviour, IUnityUI
    {
        [SerializeField] private UIDocument uiDocument;

        private Vector2Int _villageSmallRange = new Vector2Int(1, 3);
        private Vector2Int _villageMediumRange = new Vector2Int(3, 5);
        private Vector2Int _villageLargeRange = new Vector2Int(5, 10);
        
        // Current configuration
        private readonly GameConfiguration _config = new()
        {
            worldName = "New World",
            worldSize = WorldSize.Medium,
            biome = BiomeType.Temperate,
            resourceAbundance = ResourceAbundance.Normal,
            amountVillagersPerVillager = 3,
            villageDensity = VillageDensity.Medium,
            seed = 0
        };

        private MenuButton _backBtn;
        private Dictionary<BiomeType, MenuButton> _biomeButtons;
        private Dictionary<VillageDensity, MenuButton> _villageButtons;
        private Dictionary<Vector2Int, MenuButton> _populationButtons;

        // Action buttons
        private MenuButton _randomiseSeedBtn;
        private Dictionary<ResourceAbundance, MenuButton> _resourceButtons;
        private VisualElement _rootVisualElement;
        private IntegerField _seedField;
        private MenuButton _startSimulationBtn;

        // Text fields and toggles
        private TextField _worldNameField;

        // Button groups stored as dictionaries for easy management
        private Dictionary<WorldSize, MenuButton> _worldSizeButtons;


        private void Awake()
        {
            uiDocument = GetComponent<UIDocument>();
            _rootVisualElement = uiDocument.rootVisualElement;

            // Enable focus and set focusable
            _rootVisualElement.focusable = true;
            _rootVisualElement.Focus();

            InitialiseElements();
            InitialiseButtonGroups();
            InitialiseActionButtons();
        }

        private void OnEnable()
        {
            RegisterButtonGroup(_worldSizeButtons, value => _config.worldSize = value);
            RegisterButtonGroup(_biomeButtons, value => _config.biome = value);
            RegisterButtonGroup(_resourceButtons, value => _config.resourceAbundance = value);
            RegisterButtonGroup(_populationButtons, value => _config.amountVillagersPerVillager = Random.Range(value.x, value.y));
            RegisterButtonGroup(_villageButtons, value => _config.villageDensity = value);

            _randomiseSeedBtn.OnClicked += RandomiseSeed;
            _backBtn.OnClicked += ExitBtnClicked;
            _startSimulationBtn.OnClicked += OnStartSimulationClicked;

            _worldNameField.RegisterValueChangedCallback(evt => _config.worldName = evt.newValue);
            _seedField.RegisterValueChangedCallback(evt => { _config.seed = _seedField.value; });
        }

        private void OnDisable()
        {
            UnregisterButtonGroup(_worldSizeButtons);
            UnregisterButtonGroup(_biomeButtons);
            UnregisterButtonGroup(_resourceButtons);
            UnregisterButtonGroup(_populationButtons);
            UnregisterButtonGroup(_villageButtons);

            _randomiseSeedBtn.OnClicked -= RandomiseSeed;
            _backBtn.OnClicked -= ExitBtnClicked;
            _startSimulationBtn.OnClicked -= OnStartSimulationClicked;

            CleanupAllButtons();
        }

        // Events
        public event Action<EGameUIState> OnContinue;
        public event Action<EGameUIState> OnExit;

        public void ExitBtnClicked()
        {
            OnExit?.Invoke(EGameUIState.MainMenu);
        }

        public void Show()
        {
            _rootVisualElement.style.display = DisplayStyle.Flex;
        }

        public void Hide()
        {
            _rootVisualElement.style.display = DisplayStyle.None;
        }

        private void InitialiseElements()
        {
            _worldNameField = _rootVisualElement.Q<TextField>("WorldNameField");
            _seedField = _rootVisualElement.Q<IntegerField>("SeedField");
        }

        private void InitialiseButtonGroups()
        {
            // World Size
            _worldSizeButtons = new Dictionary<WorldSize, MenuButton>
            {
                { WorldSize.Small, CreateMenuButton("WorldSizeSmall") },
                { WorldSize.Medium, CreateMenuButton("WorldSizeMedium") },
                { WorldSize.Large, CreateMenuButton("WorldSizeLarge") }
            };

            // Biome
            _biomeButtons = new Dictionary<BiomeType, MenuButton>
            {
                { BiomeType.Temperate, CreateMenuButton("BiomeTemperate") },
                { BiomeType.Desert, CreateMenuButton("BiomeDesert") },
                { BiomeType.Snow, CreateMenuButton("BiomeSnow") }
            };

            // Resources
            _resourceButtons = new Dictionary<ResourceAbundance, MenuButton>
            {
                { ResourceAbundance.Scarce, CreateMenuButton("ResourceScarce") },
                { ResourceAbundance.Normal, CreateMenuButton("ResourceNormal") },
                { ResourceAbundance.Abundant, CreateMenuButton("ResourceAbundant") }
            };

            // Population
            _populationButtons = new Dictionary<Vector2Int, MenuButton>
            {
                { _villageSmallRange, CreateMenuButton("PopulationSmall") },
                { _villageMediumRange, CreateMenuButton("PopulationMedium") },
                { _villageLargeRange, CreateMenuButton("PopulationLarge") }
            };

            // Village
            _villageButtons = new Dictionary<VillageDensity, MenuButton>
            {
                { VillageDensity.Low, CreateMenuButton("VillageLow") },
                { VillageDensity.Medium, CreateMenuButton("VillageMedium") },
                { VillageDensity.High, CreateMenuButton("VillageHigh") }
            };
        }

        private void InitialiseActionButtons()
        {
            _randomiseSeedBtn = CreateMenuButton("RandomiseSeedBtn");
            _backBtn = CreateMenuButton("BackBtn");
            _startSimulationBtn = CreateMenuButton("StartSimulationBtn");
        }

        private MenuButton CreateMenuButton(string buttonName)
        {
            var button = _rootVisualElement.Q<Button>(buttonName);
            return button != null ? new MenuButton(button) : null;
        }

        private void RegisterButtonGroup<T>(Dictionary<T, MenuButton> buttonGroup, Action<T> onValueChanged)
        {
            foreach (var kvp in buttonGroup)
            {
                var value = kvp.Key;
                kvp.Value.OnClicked += () =>
                {
                    onValueChanged(value);
                    UpdateToggleGroup(buttonGroup, value);
                };
            }
        }

        private void UnregisterButtonGroup<T>(Dictionary<T, MenuButton> buttonGroup)
        {
            foreach (var menuButton in buttonGroup.Values) menuButton?.UnregisterCallbacks();
        }

        private void UpdateToggleGroup<T>(Dictionary<T, MenuButton> buttonGroup, T activeValue)
        {
            foreach (var kvp in buttonGroup)
            {
                var button = _rootVisualElement.Q<Button>(GetButtonNameFromMenuButton(kvp.Value));
                if (button != null)
                {
                    if (EqualityComparer<T>.Default.Equals(kvp.Key, activeValue))
                        button.AddToClassList("active");
                    else
                        button.RemoveFromClassList("active");
                }
            }
        }

        private string GetButtonNameFromMenuButton(MenuButton menuButton)
        {
            // Find button name by searching through all button dictionaries
            foreach (var kvp in _worldSizeButtons)
                if (kvp.Value == menuButton)
                    return GetButtonName("WorldSize", kvp.Key.ToString());

            foreach (var kvp in _biomeButtons)
                if (kvp.Value == menuButton)
                    return GetButtonName("Biome", kvp.Key.ToString());

            foreach (var kvp in _resourceButtons)
                if (kvp.Value == menuButton)
                    return GetButtonName("Resource", kvp.Key.ToString());

            foreach (var kvp in _populationButtons)
                if (kvp.Value == menuButton)
                    return $"Population{GetPopulationSize(kvp.Key.x)}";

            foreach (var kvp in _villageButtons)
                if (kvp.Value == menuButton)
                    return GetButtonName("Village", kvp.Key.ToString());

            return string.Empty;
        }

        private string GetButtonName(string prefix, string value)
        {
            return $"{prefix}{value}";
        }

        private string GetPopulationSize(int population)
        {
            return population switch
            {
                1 => "Small",
                3 => "Medium",
                5 => "Large",
                _ => string.Empty
            };
        }

        private void RandomiseSeed()
        {
            _config.seed = Random.Range(0, 1000000);
            _seedField.value = _config.seed;
        }


        private void CleanupAllButtons()
        {
            CleanupButtonGroup(_worldSizeButtons);
            CleanupButtonGroup(_biomeButtons);
            CleanupButtonGroup(_resourceButtons);
            CleanupButtonGroup(_populationButtons);
            CleanupButtonGroup(_villageButtons);

            _randomiseSeedBtn?.UnregisterCallbacks();
            _backBtn?.UnregisterCallbacks();
            _startSimulationBtn?.UnregisterCallbacks();
        }

        private void CleanupButtonGroup<T>(Dictionary<T, MenuButton> buttonGroup)
        {
            foreach (var menuButton in buttonGroup.Values) menuButton?.UnregisterCallbacks();
        }

        private void OnStartSimulationClicked()
        {
            var fileSaveExists = GameConfigManager.Instance?.WorldExists(_config.worldName) ?? false;

            //check if world name already exists
            if (!fileSaveExists)
            {
                //save game config
                GameConfigManager.Instance?.CreateNewWorld(_config);

                //emit to load the main game
                OnContinue?.Invoke(EGameUIState.MainGame);
            }
            else
            {
                //TODO: POPUP TO SHOW THAT WORLD ALREADY EXISTS
                Debug.Log("World already exists");
            }
        }
    }
}