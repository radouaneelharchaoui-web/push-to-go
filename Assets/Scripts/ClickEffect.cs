using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClickEffect : MonoBehaviour {

    public bool switchToDynamicRigidbody;

    public bool destroy;
    public GameObject destroyEffect;


    private void OnMouseDown() {
        if (switchToDynamicRigidbody) {
            if (GetComponent<Rigidbody2D>() != null)
                GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
        }

        if (destroy) {
            if (destroyEffect != null) {
                var g = Instantiate(destroyEffect);
                g.transform.position = transform.position;
            }

            Destroy(gameObject);
        }
    }
}
