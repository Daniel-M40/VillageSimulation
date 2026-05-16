using System;
using Level;
using UI_Toolkit.Components.Buttons.UI.Common.Components;
using UI_Toolkit.Enum;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI_Toolkit.PauseMenu
{
    public class PauseMenuUI : MonoBehaviour, IUnityUI
    {
        private readonly string _mainMenuButtonName = "MainMenuButton";

        private readonly string _resumeButtonName = "ResumeButton";
        private readonly string _settingsButtonName = "SettingsButton";
        private MenuButton _mainMenuBtn;

        private MenuButton _resumeBtn;
        private VisualElement _rootVisualElement;
        private MenuButton _settingsBtn;
        private UIDocument _uiDocument;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        private void Awake()
        {
            _uiDocument = GetComponent<UIDocument>();
            _rootVisualElement = _uiDocument.rootVisualElement;

            // Enable focus and set focusable
            _rootVisualElement.focusable = true;
            _rootVisualElement.Focus();

            _resumeBtn = new MenuButton(_rootVisualElement.Q<Button>(_resumeButtonName));
            _settingsBtn = new MenuButton(_rootVisualElement.Q<Button>(_settingsButtonName));
            _mainMenuBtn = new MenuButton(_rootVisualElement.Q<Button>(_mainMenuButtonName));
        }

        private void OnEnable()
        {
            _resumeBtn.OnClicked += ExitBtnClicked;
            _settingsBtn.OnClicked += OnSettingsBtnOnClick;
            _mainMenuBtn.OnClicked += OnMainMenuBtnOnClick;

            _resumeBtn.RegisterCallbacks();
            _settingsBtn.RegisterCallbacks();
            _mainMenuBtn.RegisterCallbacks();

            _rootVisualElement.RegisterCallback<KeyDownEvent>(EscapePressed);
        }

        private void OnDisable()
        {
            _resumeBtn.OnClicked -= ExitBtnClicked;
            _settingsBtn.OnClicked -= OnSettingsBtnOnClick;
            _mainMenuBtn.OnClicked -= OnMainMenuBtnOnClick;

            _resumeBtn.UnregisterCallbacks();
            _settingsBtn.UnregisterCallbacks();
            _mainMenuBtn.UnregisterCallbacks();

            _rootVisualElement.UnregisterCallback<KeyDownEvent>(EscapePressed);
        }

        //EVENTS
        public event Action<EGameUIState> OnContinue;
        public event Action<EGameUIState> OnExit;

        public void ExitBtnClicked()
        {
            OnContinue?.Invoke(EGameUIState.MainGame);
        }

        public void Show()
        {
            Time.timeScale = 0f;
            _rootVisualElement.style.display = DisplayStyle.Flex;
        }

        public void Hide()
        {
            Time.timeScale = 1f;
            _rootVisualElement.style.display = DisplayStyle.None;
        }

        public event Action<EGameUIState> OnMainMenuBtnPressed;
        public event Action<EGameUIState> OnSettingsBtnPressed;

        private void EscapePressed(KeyDownEvent evt)
        {
            if (evt.keyCode == KeyCode.Escape)
                OnExit?.Invoke(EGameUIState.MainGame);
        }

        private void OnMainMenuBtnOnClick()
        {
            //Update world meta data
            GameConfigManager.Instance?.SaveCurrentWorld();

            OnMainMenuBtnPressed?.Invoke(EGameUIState.MainMenu);
        }

        private void OnSettingsBtnOnClick()
        {
            OnSettingsBtnPressed?.Invoke(EGameUIState.Settings);
        }
    }
}