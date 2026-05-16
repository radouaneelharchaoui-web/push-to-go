using UnityEngine;

public class GamepadInputHandler : MonoBehaviour
{
    public static GamepadInputHandler Instance { get; private set; }

    public enum GameScreen { MainMenu, LevelSelection, Gameplay, LevelComplete }
    public static GameScreen CurrentScreen = GameScreen.MainMenu;

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        if (!PlatformManager.UseGamepadNavigation) return;
        HandleCancel();
        HandleGameplayBoost();
    }

    void HandleCancel()
    {
        if (!Input.GetButtonDown("Cancel")) return;
        switch (CurrentScreen)
        {
            case GameScreen.LevelSelection:
                Menu._instance.OnClickBack();
                break;
            case GameScreen.Gameplay:
            case GameScreen.LevelComplete:
                GameUi._instance.OnClickHome();
                break;
        }
    }

    void HandleGameplayBoost()
    {
        if (CurrentScreen != GameScreen.Gameplay) return;
        if (GameUi._instance == null || GameUi._instance.player == null) return;
        if (!PlatformManager.IsFireTV)
            GameUi._instance.SetGamepadBoost(Input.GetButton("Submit"));
    }
}
