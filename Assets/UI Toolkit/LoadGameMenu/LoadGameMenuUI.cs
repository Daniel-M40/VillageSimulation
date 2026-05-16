using System;
using System.Collections.Generic;
using System.Linq;
using Level;
using UI_Toolkit.Components.Buttons.UI.Common.Components;
using UI_Toolkit.Enum;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI_Toolkit.LoadGameMenu
{
    public class LoadGameUI : MonoBehaviour, IUnityUI
    {
        [SerializeField] private UIDocument uiDocument;

        private MenuButton _backBtn;
        private MenuButton _deleteWorldBtn;
        private VisualElement _emptyState;
        private MenuButton _loadWorldBtn;
        private VisualElement _rootVisualElement;
        private WorldItemUI _selectedWorldItem;

        private readonly List<WorldItemUI> _worldItems = new();

        private ScrollView _worldScrollView;

        private void Awake()
        {
            uiDocument = GetComponent<UIDocument>();
            _rootVisualElement = uiDocument.rootVisualElement;

            InitialiseElements();
            InitialiseButtons();
        }

        private void OnEnable()
        {
            _backBtn.OnClicked += ExitBtnClicked;
            _deleteWorldBtn.OnClicked += OnDeleteWorldClicked;
            _loadWorldBtn.OnClicked += OnLoadWorldClicked;

            LoadWorldList();
        }

        private void OnDisable()
        {
            _backBtn.OnClicked -= ExitBtnClicked;
            _deleteWorldBtn.OnClicked -= OnDeleteWorldClicked;
            _loadWorldBtn.OnClicked -= OnLoadWorldClicked;

            CleanupButtons();
        }

        public event Action<EGameUIState> OnContinue;
        public event Action<EGameUIState> OnExit;

        public void ExitBtnClicked()
        {
            OnExit?.Invoke(EGameUIState.MainMenu);
        }


        public void Show()
        {
            _rootVisualElement.style.display = DisplayStyle.Flex;
            LoadWorldList();
        }

        public void Hide()
        {
            _rootVisualElement.style.display = DisplayStyle.None;
        }

        private void InitialiseElements()
        {
            _worldScrollView = _rootVisualElement.Q<ScrollView>("WorldScrollView");
            _emptyState = _rootVisualElement.Q<VisualElement>("EmptyState");
        }

        private void InitialiseButtons()
        {
            _backBtn = new MenuButton(_rootVisualElement.Q<Button>("BackBtn"));
            _deleteWorldBtn = new MenuButton(_rootVisualElement.Q<Button>("DeleteWorldBtn"));
            _loadWorldBtn = new MenuButton(_rootVisualElement.Q<Button>("LoadWorldBtn"));

            // Initially disable delete and load buttons
            _deleteWorldBtn.Disable();
            _loadWorldBtn.Disable();
        }

        private void LoadWorldList()
        {
            // Clear existing items
            _worldScrollView.Clear();
            _worldItems.Clear();
            _selectedWorldItem = null;

            // Get all world metadata
            var worlds = GameConfigManager.Instance?.GetAllWorldMetadata();

            if (worlds == null || worlds.Length == 0)
            {
                ShowEmptyState();
                return;
            }

            HideEmptyState();

            // Filter worlds on most recent play time
            worlds = worlds.OrderByDescending(x => x.lastModifiedDate).ToArray();

            // Create UI for each world
            foreach (var world in worlds)
                if (world != null)
                    CreateWorldItem(world);

            UpdateButtonStates();
        }

        private void CreateWorldItem(WorldMetadata metadata)
        {
            var worldItem = new VisualElement();
            worldItem.AddToClassList("world-item");

            // World Info Section
            var worldInfo = new VisualElement();
            worldInfo.AddToClassList("world-info");

            var worldName = new Label(metadata.worldName);
            worldName.AddToClassList("world-name");
            worldInfo.Add(worldName);

            // World Details
            var worldDetails = new VisualElement();
            worldDetails.AddToClassList("world-details");

            var sizeDetail = new Label($"Size: {metadata.worldSize}");
            sizeDetail.AddToClassList("world-detail");
            worldDetails.Add(sizeDetail);

            var biomeDetail = new Label($"Biome: {metadata.biome}");
            biomeDetail.AddToClassList("world-detail");
            worldDetails.Add(biomeDetail);

            var populationDetail = new Label($"Population: {metadata.currentPopulation}");
            populationDetail.AddToClassList("world-detail");
            worldDetails.Add(populationDetail);

            worldInfo.Add(worldDetails);
            worldItem.Add(worldInfo);

            // World Meta Section
            var worldMeta = new VisualElement();
            worldMeta.AddToClassList("world-meta");

            var lastPlayed = new Label($"Last played: {metadata.lastModifiedDate}");
            lastPlayed.AddToClassList("world-date");
            worldMeta.Add(lastPlayed);

            var playTime = new Label($"Playtime: {metadata.GetFormattedPlayTime()}");
            playTime.AddToClassList("world-playtime");
            worldMeta.Add(playTime);

            worldItem.Add(worldMeta);

            // Click handler
            var itemUI = new WorldItemUI(worldItem, metadata);
            itemUI.OnClicked += () => SelectWorldItem(itemUI);

            _worldItems.Add(itemUI);
            _worldScrollView.Add(worldItem);
        }

        private void SelectWorldItem(WorldItemUI item)
        {
            // Deselect previous item
            if (_selectedWorldItem != null) _selectedWorldItem.Deselect();

            // Select new item
            _selectedWorldItem = item;
            _selectedWorldItem.Select();

            UpdateButtonStates();
        }

        private void UpdateButtonStates()
        {
            var hasSelection = _selectedWorldItem != null;

            if (hasSelection)
            {
                _deleteWorldBtn.Enable();
                _loadWorldBtn.Enable();
            }
            else
            {
                _deleteWorldBtn.Disable();
                _loadWorldBtn.Disable();
            }
        }

        private void ShowEmptyState()
        {
            _emptyState.AddToClassList("visible");
            _worldScrollView.style.display = DisplayStyle.None;
        }

        private void HideEmptyState()
        {
            _emptyState.RemoveFromClassList("visible");
            _worldScrollView.style.display = DisplayStyle.Flex;
        }

        private void OnLoadWorldClicked()
        {
            if (_selectedWorldItem != null)
            {
                //load world selected
                var bSuccessfullyLoaded = GameConfigManager.Instance?.LoadWorld(_selectedWorldItem.Metadata.worldName);

                //successfully loaded then emit to load the scene
                if (bSuccessfullyLoaded == true) OnContinue?.Invoke(EGameUIState.MainGame);
            }
        }

        private void OnDeleteWorldClicked()
        {
            if (_selectedWorldItem != null)
            {
                var worldName = _selectedWorldItem.Metadata.worldName;

                // Show confirmation dialog (you can implement this)
                Debug.Log($"Deleting world: {worldName}");

                GameConfigManager.Instance?.DeleteWorld(worldName);

                // Refresh the list
                LoadWorldList();
            }
        }

        private void CleanupButtons()
        {
            _backBtn?.UnregisterCallbacks();
            _deleteWorldBtn?.UnregisterCallbacks();
            _loadWorldBtn?.UnregisterCallbacks();

            foreach (var item in _worldItems) item.Cleanup();
        }
    }

    // Helper class to manage individual world items
    public class WorldItemUI
    {
        public WorldItemUI(VisualElement element, WorldMetadata metadata)
        {
            Element = element;
            Metadata = metadata;

            Element.RegisterCallback<ClickEvent>(evt => OnClicked?.Invoke());
        }

        public VisualElement Element { get; }
        public WorldMetadata Metadata { get; }
        public event Action OnClicked;

        public void Select()
        {
            Element.AddToClassList("selected");
        }

        public void Deselect()
        {
            Element.RemoveFromClassList("selected");
        }

        public void Cleanup()
        {
            Element.UnregisterCallback<ClickEvent>(evt => OnClicked?.Invoke());
        }
    }
}