using UI_Toolkit.Enum;
using UI_Toolkit.LoadingScreen;
using UI_Toolkit.MainGame;
using UI_Toolkit.PauseMenu;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace UI_Toolkit.Controllers
{
    public class MainGameController : MonoBehaviour
    {
        [SerializeField] private MainGameUI mainGameUI;
        [SerializeField] private SettingsMenu.SettingsMenu settingsMenu;
        [SerializeField] private PauseMenuUI pauseMenu;
        [SerializeField] private LoadingScreenUI loadingScreen;

        [SerializeField] private SceneField mainMenuScene;

        private void Start()
        {
            if (UnityUIManager.Instance == null) Debug.LogError($"{nameof(UnityUIManager)} not found");

            // Register this scene's menus
            UnityUIManager.Instance.RegisterMenu(EGameUIState.MainGame, mainGameUI);
            UnityUIManager.Instance.RegisterMenu(EGameUIState.Settings, settingsMenu);
            UnityUIManager.Instance.RegisterMenu(EGameUIState.PauseMenu, pauseMenu);
            UnityUIManager.Instance.RegisterMenu(EGameUIState.LoadingScreen, loadingScreen);

            //MAIN GAME
            mainGameUI.OnContinue += UnityUIManager.Instance.ShowMenu;
            mainGameUI.OnExit += UnityUIManager.Instance.ShowMenu;
            mainGameUI.OnPauseClick += UnityUIManager.Instance.ShowMenu;

            //LOADING SCREEN
            loadingScreen.OnContinue += UnityUIManager.Instance.ShowMenu;
            loadingScreen.OnExit += UnityUIManager.Instance.ShowMenu;

            //PAUSE MENU
            pauseMenu.OnContinue += UnityUIManager.Instance.ShowMenu;
            pauseMenu.OnExit += UnityUIManager.Instance.ShowMenu;
            pauseMenu.OnSettingsBtnPressed += _ => UnityUIManager.Instance.ShowMenu(EGameUIState.Settings);
            pauseMenu.OnMainMenuBtnPressed += _ =>
            {
                //TODO: ASK THE USER IF THEY WANT TO SAVE THE GAME
                SceneManager.LoadScene(mainMenuScene);
            };

            //SETTINGS MENU
            settingsMenu.OnContinue += UnityUIManager.Instance.ShowMenu;
            settingsMenu.OnExit += _ => UnityUIManager.Instance.ShowMenu(EGameUIState.PauseMenu);

            //when this scene loads show the loading screen
            UnityUIManager.Instance.ShowMenu(EGameUIState.LoadingScreen);
        }

        private void OnDestroy()
        {
            //MAIN GAME
            mainGameUI.OnContinue -= UnityUIManager.Instance.ShowMenu;
            mainGameUI.OnExit -= UnityUIManager.Instance.ShowMenu;
            mainGameUI.OnPauseClick -= UnityUIManager.Instance.ShowMenu;

            //LOADING SCREEN
            loadingScreen.OnContinue -= UnityUIManager.Instance.ShowMenu;
            loadingScreen.OnExit -= UnityUIManager.Instance.ShowMenu;

            //PAUSE MENU
            pauseMenu.OnContinue += UnityUIManager.Instance.ShowMenu;
            pauseMenu.OnExit += UnityUIManager.Instance.ShowMenu;

            //SETTINGS
            settingsMenu.OnContinue -= UnityUIManager.Instance.ShowMenu;

            //UNREGISTER FROM UI MANAGER
            UnityUIManager.Instance.UnregisterMenusForState(EGameUIState.MainGame);
            UnityUIManager.Instance.UnregisterMenusForState(EGameUIState.Settings);
            UnityUIManager.Instance.UnregisterMenusForState(EGameUIState.PauseMenu);
            UnityUIManager.Instance.UnregisterMenusForState(EGameUIState.LoadingScreen);
        }
    }
}