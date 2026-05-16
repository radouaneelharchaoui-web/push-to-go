using UnityEngine;
using UnityEngine.UI;

public class Skin : MonoBehaviour {

    public int id;
    public int price;
    public Text buttonText;
    public GameObject coin;
    public Vector3 offset;
    public Image skinImage;


    bool IsPurchased() {
        if (PlayerPrefs.GetInt("SKIN" + id) == 1)
            return true;
        else return false;
    }

    public void SetUpSkin() {
        if (IsPurchased()) {
            buttonText.text = "Choose";
            coin.SetActive(false);
            buttonText.transform.localPosition = new Vector3(0, 5.8f, 0);
        } else {
            buttonText.text = price.ToString();
            coin.SetActive(true);
        }

    }

    public void OnClickButton() {
        if (IsPurchased()) {
            SkinManager._instance.GetSkin().buttonText.text = "Choose";
            SkinManager._instance.skinId = id;
            buttonText.text = "SELECTED";

            PlayerPrefs.SetInt("CURRENT_SKIN", id);
        } else {
            if (CoinManager._instance.coins >= price) {
                CoinManager._instance.AddCoins(-price);
                PlayerPrefs.SetInt("SKIN" + id, 1);

                SetUpSkin();

                MessageHandler._instance.ShowMessage("Successful purchase", 2f, Color.green);
            } else {
                MessageHandler._instance.ShowMessage("You don't have enough coins :(", 2f, Color.red);
            }
        }
    }
}
