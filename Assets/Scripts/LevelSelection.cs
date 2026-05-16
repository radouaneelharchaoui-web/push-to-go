using UnityEngine;
using UnityEngine.UI;

public class LevelSelection : MonoBehaviour {

    public static LevelSelection _instance;

    public Scrollbar scrollBar;

    public GameObject[] levels;

    float scrollValue;

    private void Awake() {
        _instance = this;
    }

	void Update () {
        scrollBar.value += scrollValue * Time.deltaTime * .5f;

        if (PlatformManager.UseGamepadNavigation &&
            GamepadInputHandler.CurrentScreen == GamepadInputHandler.GameScreen.LevelSelection)
        {
            float h = Input.GetAxis("Horizontal");
            if (Mathf.Abs(h) > 0.8f)
                scrollBar.value += h * Time.deltaTime * 0.3f;
        }
    }

    public void MoveScrollbarButton(int value) {
        scrollValue = value;
    }
}
