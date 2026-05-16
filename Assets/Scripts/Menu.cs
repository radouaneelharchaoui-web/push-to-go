using UnityEngine;

public class Menu : MonoBehaviour {

    public static Menu _instance;

    public GameObject playButton;
    public GameObject levelSelectionMenu, mainMenu, gameUI;


    private void Awake() {
        _instance = this;
    }

    void Start()
    {
        UINavigationManager.SetFirstSelected(mainMenu);
        GamepadInputHandler.CurrentScreen = GamepadInputHandler.GameScreen.MainMenu;
    }

    public void OnClickPlay() {
        playButton.SetActive(false);
        levelSelectionMenu.SetActive(true);
        UINavigationManager.SetFirstSelected(levelSelectionMenu);
        GamepadInputHandler.CurrentScreen = GamepadInputHandler.GameScreen.LevelSelection;
    }

    public void OnClickBack()
    {
        levelSelectionMenu.SetActive(false);
        playButton.SetActive(true);
        UINavigationManager.SetFirstSelected(mainMenu);
        GamepadInputHandler.CurrentScreen = GamepadInputHandler.GameScreen.MainMenu;
    }
}
