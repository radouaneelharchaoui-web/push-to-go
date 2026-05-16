
using UnityEngine;

public class Star : MonoBehaviour {

    public GameObject particle;

    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.tag == "Player") {

            if (particle != null) {
                var g = Instantiate(particle);
                g.transform.position = transform.position;
            }

            GameUi._instance.StarCollected();

            Destroy(gameObject);
        }
    }
}
