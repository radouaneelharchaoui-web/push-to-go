
using UnityEngine;
using UnityEngine.UI;

public class Level : MonoBehaviour {

    public int level;
    public Text levelText;
    public int starsToUnlock;
    public GameObject unlockedObject, lockedObject;
    public GameObject[] stars;
  
	void Start () {
        level = transform.GetSiblingIndex() + 1;
        levelText.text = level.ToString();
        SetLevelObject();
    }

    private void OnEnable() {
        SetLevelObject();
    }

    public void OnClick() {
        Menu._instance.mainMenu.SetActive(false);
        Menu._instance.gameUI.SetActive(true);

        var g = Instantiate(LevelSelection._instance.levels[level - 1]);
        g.GetComponent<LevelPrefab>().level = level;
        g.transform.localScale = Vector3.one;
        g.transform.localPosition = Vector3.zero;

        GameUi._instance.currentLevelObj = g;
        GameUi._instance.DeactivateAllGoldStars();
    }

    public void OnClickLocked() {
        MessageHandler._instance.ShowMessage("Collect " + starsToUnlock + " stars", 1.5f, Color.red);
    }

    void SetLevelObject() {
        for (int i = 0; i < stars.Length; i++) {
            stars[i].SetActive(false);
        }

        if (starsToUnlock > StarManager._instance.starsCollected) {
            unlockedObject.SetActive(false);
            lockedObject.SetActive(true);
        } else {
            unlockedObject.SetActive(true);
            lockedObject.SetActive(false);

            for (int i = 0; i < PlayerPrefs.GetInt("LEVEL_STAR" + level.ToString()); i++) {
                stars[i].SetActive(true);
            }
        }
    }
}
