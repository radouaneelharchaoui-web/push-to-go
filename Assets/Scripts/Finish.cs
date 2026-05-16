using UnityEngine;

public class Finish : MonoBehaviour {

    public GameObject[] particles;

    void Start() {
        var g = Instantiate(Resources.Load<GameObject>("Particles/FinishStars"));
        g.transform.SetParent(transform);
        g.transform.localPosition = Vector3.zero;
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.tag == "Player") {
            GameUi._instance.LevelCompleted();

            if (particles.Length > 0) {
                var g = Instantiate(particles[Random.Range(0, particles.Length)]);
                g.transform.localScale = Vector3.one * 1.5f;
                g.transform.position = transform.position + Vector3.up * 1.5f;
            }
        }
    }
}
