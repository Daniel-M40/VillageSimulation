using UI_Toolkit.Enum;
using UI_Toolkit.LoadGameMenu;
using UI_Toolkit.MainMenu;
using UI_Toolkit.NewGame;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace UI_Toolkit.Controllers
{
    public class MainMenuController : MonoBehaviour
    {
        [SerializeField] private MainMenuUI mainMenuUI;
        [SerializeField] private SettingsMenu.SettingsMenu settingsMenu;
        [SerializeField] private NewGameUI newGameUI;
        [SerializeField] private LoadGameUI loadGameMenu;

        [SerializeField] private SceneField mainGameScene;

        private void Start()
        {
            if (UnityUIManager.Instance == null) Debug.LogError($"{nameof(UnityUIManager)} not found");

            // Register this scene's menus
            UnityUIManager.Instance.RegisterMenu(EGameUIState.MainMenu, mainMenuUI);
            UnityUIManager.Instance.RegisterMenu(EGameUIState.Settings, settingsMenu);
            UnityUIManager.Instance.RegisterMenu(EGameUIState.NewGame, newGameUI);
            UnityUIManager.Instance.RegisterMenu(EGameUIState.LoadGame, loadGameMenu);

            // Subscribe to events

            //continue the most recent world played
            mainMenuUI.OnContinueRecentGame += () => { SceneManager.LoadScene(mainGameScene); };

            mainMenuUI.OnContinue += UnityUIManager.Instance.ShowMenu;
            mainMenuUI.OnExit += UnityUIManager.Instance.ShowMenu;

            settingsMenu.OnContinue += UnityUIManager.Instance.ShowMenu;
            settingsMenu.OnExit += _ => UnityUIManager.Instance.ShowMenu(EGameUIState.MainMenu);

            //Load main game scene
            newGameUI.OnContinue += _ => { SceneManager.LoadScene(mainGameScene); };

            newGameUI.OnExit += UnityUIManager.Instance.ShowMenu;

            //LOAD GAME
            loadGameMenu.OnContinue += _ => { SceneManager.LoadScene(mainGameScene); };
            loadGameMenu.OnExit += UnityUIManager.Instance.ShowMenu;

            UnityUIManager.Instance.ShowMenu(EGameUIState.MainMenu);
        }

        private void OnDestroy()
        {
            // Unsubscribe events
            mainMenuUI.OnContinue -= UnityUIManager.Instance.ShowMenu;
            mainMenuUI.OnExit -= UnityUIManager.Instance.ShowMenu;

            settingsMenu.OnContinue -= UnityUIManager.Instance.ShowMenu;

            mainMenuUI.OnContinue -= UnityUIManager.Instance.ShowMenu;
            mainMenuUI.OnExit -= UnityUIManager.Instance.ShowMenu;

            UnityUIManager.Instance.UnregisterMenusForState(EGameUIState.MainMenu);
            UnityUIManager.Instance.UnregisterMenusForState(EGameUIState.Settings);
            UnityUIManager.Instance.UnregisterMenusForState(EGameUIState.NewGame);
            UnityUIManager.Instance.UnregisterMenusForState(EGameUIState.LoadGame);
        }
    }
}