using UnityEngine;
using UnityEngine.UI;

public class StarManager : MonoBehaviour {

    public static StarManager _instance;

    public int starsCollected;
    public Text starsText;

    private void Awake() {
        _instance = this;
    }

	void Start () {
        starsCollected = PlayerPrefs.GetInt("ALL_STARS");
        SetText();
	}

    public void SetText() {
        starsCollected = PlayerPrefs.GetInt("ALL_STARS");
        starsText.text = starsCollected + " / 300";
    }
}
