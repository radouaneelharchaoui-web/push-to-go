using UnityEngine;
using UnityEngine.UI;

public class LevelPrefab : MonoBehaviour {

    public int level;
    public bool canPlayerMove = true;

	void Start () {
        GameUi._instance.levelText.GetComponent<Text>().text = level.ToString();

        GameUi._instance.moveButton.GetComponent<Button>().interactable = canPlayerMove;

        if (PlatformManager.IsFireTV && canPlayerMove)
        {
            GameUi._instance.SetAutoMove(true);
            GameUi._instance.moveButton.SetActive(false);
        }

        GamepadInputHandler.CurrentScreen = GamepadInputHandler.GameScreen.Gameplay;
	}

}
