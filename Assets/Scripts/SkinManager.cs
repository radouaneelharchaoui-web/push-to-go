using UnityEngine;

public class SkinManager : MonoBehaviour {

    public static SkinManager _instance;

    public Skin[] skins;
    public int skinId;

    private void Awake() {
        _instance = this;
    }

    void Start () {
        skinId = PlayerPrefs.GetInt("CURRENT_SKIN");

		foreach (Skin s in skins) {
            s.SetUpSkin();

            if (s.id == skinId) {
                s.buttonText.text = "SELECTED";
            }
        }
	}

    public Skin GetSkin() {
        foreach (Skin s in skins) {
            if (s.id == skinId)
                return s;
        }

        return skins[0];
    }
}
