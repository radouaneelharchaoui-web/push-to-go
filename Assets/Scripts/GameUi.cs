using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class GameUi : MonoBehaviour {

    public static GameUi _instance;
    public Player player;

    public GameObject currentLevelObj;

    public GameObject[] goldStars;
    int starsCollectedNum = 0;

    public GameObject levelCompleted;
    public GameObject coinCollectedObject;
    public GameObject[] completedStars;

    public GameObject levelText;

    public GameObject moveButton;

    public Image failedEffect;

    private bool isTouchHeld = false;
    private bool isAutoMoving = false;
    private bool isGamepadBoost = false;

    private void Awake() {
        _instance = this;
    }

    public void OnMouseDown() {
        if (moveButton.GetComponent<Button>().interactable)
        {
            isTouchHeld = true;
            UpdateSpeedingState();
        }
    }

    public void OnMouseUp() {
        if (moveButton.GetComponent<Button>().interactable)
        {
            isTouchHeld = false;
            UpdateSpeedingState();
        }
    }

    public void SetAutoMove(bool v) {
        isAutoMoving = v;
        UpdateSpeedingState();
    }

    public void SetGamepadBoost(bool v) {
        isGamepadBoost = v;
        UpdateSpeedingState();
    }

    private void UpdateSpeedingState() {
        if (player == null) return;
        bool canMove = moveButton.GetComponent<Button>().interactable;
        player.isSpeeding = canMove && (isAutoMoving || isGamepadBoost || isTouchHeld);
    }

    public void StarCollected() {
        goldStars[starsCollectedNum].SetActive(true);
        starsCollectedNum++;
    }

    public void DeactivateAllGoldStars() {
        foreach (GameObject g in goldStars)
            g.SetActive(false);

        starsCollectedNum = 0;
    }

    public void LevelCompleted() {
        Invoke("ActivateLevelCompletedUi", 1.0f);
        GamepadInputHandler.CurrentScreen = GamepadInputHandler.GameScreen.LevelComplete;
        foreach (GameObject g in completedStars)
            g.SetActive(false);

        for (int i = 0; i < starsCollectedNum; i++) {
            completedStars[i].SetActive(true);
        }

        player.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;

        coinCollectedObject.SetActive(false);
        if (starsCollectedNum > 0 && PlayerPrefs.GetInt("LEVEL_STAR" + currentLevelObj.GetComponent<LevelPrefab>().level) < 1) {
            coinCollectedObject.SetActive(true);
            CoinManager._instance.AddCoins(25);
        }

        PlayerPrefsStars();
    }

    public void OnClickHome() {
        Destroy(currentLevelObj);
        isAutoMoving = isGamepadBoost = isTouchHeld = false;
        moveButton.SetActive(true);
        levelCompleted.SetActive(false);
        Menu._instance.gameUI.SetActive(false);
        Menu._instance.mainMenu.SetActive(true);
        GamepadInputHandler.CurrentScreen = GamepadInputHandler.GameScreen.MainMenu;
        UINavigationManager.SetFirstSelected(Menu._instance.mainMenu);
    }

    void ActivateLevelCompletedUi() {
        levelCompleted.SetActive(true);
    }


    public void NextLevel() {
        Destroy(currentLevelObj);
        isAutoMoving = isGamepadBoost = isTouchHeld = false;
        var g = Instantiate(LevelSelection._instance.levels[(currentLevelObj.GetComponent<LevelPrefab>().level)]);
        g.transform.localScale = Vector3.one;
        g.transform.localPosition = Vector3.zero;
        g.GetComponent<LevelPrefab>().level = currentLevelObj.GetComponent<LevelPrefab>().level + 1;

        currentLevelObj = g;

        DeactivateAllGoldStars();
        levelCompleted.SetActive(false);
        GamepadInputHandler.CurrentScreen = GamepadInputHandler.GameScreen.Gameplay;
    }

    public void RestartLevel() {
        StartCoroutine(FailedAnim());
        isAutoMoving = isGamepadBoost = isTouchHeld = false;
        Destroy(currentLevelObj);
        var g = Instantiate(LevelSelection._instance.levels[(currentLevelObj.GetComponent<LevelPrefab>().level) - 1]);
        g.transform.localScale = Vector3.one;
        g.transform.localPosition = Vector3.zero;
        g.GetComponent<LevelPrefab>().level = currentLevelObj.GetComponent<LevelPrefab>().level;

        currentLevelObj = g;

        DeactivateAllGoldStars();
        GamepadInputHandler.CurrentScreen = GamepadInputHandler.GameScreen.Gameplay;
    }

    IEnumerator FailedAnim() {
        failedEffect.gameObject.SetActive(true);

        float t = 0;
        while (t < 1) {
            t += Time.deltaTime * 3;
            failedEffect.color = new Color(1, 0, 0, t / 2f);

            yield return null;
        }

        while (t > 0) {
            t -= Time.deltaTime * 3;
            failedEffect.color = new Color(1, 0, 0, t / 2f);

            yield return null;
        }

        failedEffect.gameObject.SetActive(false);
    }

    void PlayerPrefsStars() {
        int previousStars = PlayerPrefs.GetInt("LEVEL_STAR" + currentLevelObj.GetComponent<LevelPrefab>().level);
        if (previousStars < starsCollectedNum) {
            PlayerPrefs.SetInt("ALL_STARS", PlayerPrefs.GetInt("ALL_STARS") - previousStars + starsCollectedNum);
            PlayerPrefs.SetInt("LEVEL_STAR" + currentLevelObj.GetComponent<LevelPrefab>().level, starsCollectedNum);
        }

        StarManager._instance.SetText();
    }
}
