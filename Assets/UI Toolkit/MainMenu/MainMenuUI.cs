using System;
using System.Linq;
using Level;
using UI_Toolkit.Components.Buttons.UI.Common.Components;
using UI_Toolkit.Enum;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI_Toolkit.MainMenu
{
    public class MainMenuUI : MonoBehaviour, IUnityUI
    {
        [SerializeField] private UIDocument uiDocument;

        // MenuButton wrappers
        private MenuButton _continueGameBtn;
        private MenuButton _exitGameBtn;
        private MenuButton _loadGameBtn;
        private MenuButton _newGameBtn;
        private VisualElement _rootVisualElement;
        private MenuButton _settingsBtn;

        private readonly string continueGameBtnText = "ContinueGameBtn";
        private readonly string exitGameBtnText = "ExitGameBtn";
        private readonly string loadGameBtnText = "LoadGameBtn";
        private readonly string newGameBtnText = "NewGameBtn";
        private readonly string settingsBtnText = "SettingsBtn";

        private WorldMetadata[] worldMetaData;

        private void Awake()
        {
            uiDocument = GetComponent<UIDocument>();
            _rootVisualElement = uiDocument.rootVisualElement;

            // Enable focus and set focusable
            _rootVisualElement.focusable = true;
            _rootVisualElement.Focus();

            // Initialise MenuButtons
            _continueGameBtn = new MenuButton(_rootVisualElement.Q<Button>(continueGameBtnText));
            _newGameBtn = new MenuButton(_rootVisualElement.Q<Button>(newGameBtnText));
            _loadGameBtn = new MenuButton(_rootVisualElement.Q<Button>(loadGameBtnText));
            _settingsBtn = new MenuButton(_rootVisualElement.Q<Button>(settingsBtnText));
            _exitGameBtn = new MenuButton(_rootVisualElement.Q<Button>(exitGameBtnText));

            //hide continue game button for now
            _continueGameBtn.Hide();
        }

        private void Start()
        {
            //check if we have any saved game states
            if (GameConfigManager.Instance != null)
            {
                worldMetaData = GameConfigManager.Instance.GetAllWorldMetadata();

                //order by most recent play time
                worldMetaData = worldMetaData.OrderByDescending(x => x.lastModifiedDate).ToArray();

                if (worldMetaData.Length > 0) _continueGameBtn.Show();
            }
        }

        private void OnEnable()
        {
            // Subscribe to MenuButton events
            _continueGameBtn.OnClicked += OnContinueGameClicked;
            _newGameBtn.OnClicked += OnNewGameClicked;
            _loadGameBtn.OnClicked += OnLoadGameClicked;
            _settingsBtn.OnClicked += OnSettingsClicked;
            _exitGameBtn.OnClicked += ExitBtnClicked;
        }

        private void OnDisable()
        {
            // Unsubscribe from MenuButton events
            _continueGameBtn.OnClicked -= OnContinueGameClicked;
            _newGameBtn.OnClicked -= OnNewGameClicked;
            _loadGameBtn.OnClicked -= OnLoadGameClicked;
            _settingsBtn.OnClicked -= OnSettingsClicked;
            _exitGameBtn.OnClicked -= ExitBtnClicked;

            // Cleanup MenuButtons
            _continueGameBtn?.UnregisterCallbacks();
            _newGameBtn?.UnregisterCallbacks();
            _loadGameBtn?.UnregisterCallbacks();
            _settingsBtn?.UnregisterCallbacks();
            _exitGameBtn?.UnregisterCallbacks();
        }

        public event Action<EGameUIState> OnContinue;
        public event Action<EGameUIState> OnExit;

        public void ExitBtnClicked()
        {
#if UNITY_EDITOR
            EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
        }

        public void Show()
        {
            _rootVisualElement.style.display = DisplayStyle.Flex;
        }

        public void Hide()
        {
            _rootVisualElement.style.display = DisplayStyle.None;
        }

        public event Action OnContinueRecentGame;

        private void OnContinueGameClicked()
        {
            var worldName = worldMetaData[0].worldName;

            if (GameConfigManager.Instance != null)
                GameConfigManager.Instance.SetCurrentWorldName(worldName);

            OnContinueRecentGame?.Invoke();
        }

        private void OnNewGameClicked()
        {
            OnContinue?.Invoke(EGameUIState.NewGame);
        }

        private void OnLoadGameClicked()
        {
            OnContinue?.Invoke(EGameUIState.LoadGame);
        }

        private void OnSettingsClicked()
        {
            OnContinue?.Invoke(EGameUIState.Settings);
        }
    }
}