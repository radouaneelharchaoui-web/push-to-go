
using UnityEngine;

public class CoinManager : MonoBehaviour {

    public static CoinManager _instance;

    public int coins;

    private void Awake() {
        _instance = this;
    }

    void Start () {
        coins = PlayerPrefs.GetInt("COINS", 25);
	}
	
    public void AddCoins(int value) {
        coins += value;

        PlayerPrefs.SetInt("COINS", coins);
    }
}
