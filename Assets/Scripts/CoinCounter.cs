
using UnityEngine;
using UnityEngine.UI;


public class CoinCounter : MonoBehaviour {

    Text text;

	void Start () {
        text = GetComponent<Text>();
	}
	

	void Update () {
        text.text = CoinManager._instance.coins. ToString();
	}
}
