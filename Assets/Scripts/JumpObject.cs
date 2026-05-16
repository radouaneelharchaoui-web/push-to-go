using System.Collections;
using UnityEngine;

public class JumpObject : MonoBehaviour {

    public GameObject particleEffect;

    public Vector2 velocityModifier;

    public float downScale = 3;

    private void OnCollisionEnter2D(Collision2D collision) {
        if (collision.gameObject.GetComponent<JumpMovement>() || collision.gameObject.tag == "Player") {
            StartCoroutine(JumpAnim());

            if (particleEffect != null) {
                if (particleEffect != null) {
                    var g = Instantiate(particleEffect);
                    g.transform.position = transform.position + Vector3.up * 1.5f;
                }
            }
        }
    }

    IEnumerator JumpAnim() {
        float t = 0;
        float baseScaleY = transform.localScale.y, basePosY = transform.localPosition.y;
        float downScaleY = transform.localScale.y * .8f, downPosY = transform.localPosition.y - (baseScaleY - downScaleY) * downScale;

        while (t < 1f) {
            t += Time.deltaTime * 5f;

            transform.localScale = new Vector3(transform.localScale.x, Mathf.Lerp(baseScaleY, downScaleY, t ), transform.localScale.z);
            transform.localPosition = new Vector3(transform.localPosition.x, Mathf.Lerp(basePosY, downPosY, t), transform.localPosition.z);

            yield return null;
        }

        while (t > 0) {
            t -= Time.deltaTime * 5f;

            transform.localScale = new Vector3(transform.localScale.x, Mathf.Lerp(baseScaleY, downScaleY, t), transform.localScale.z);
            transform.localPosition = new Vector3(transform.localPosition.x, Mathf.Lerp(basePosY, downPosY, t), transform.localPosition.z);
            yield return null;
        }
    }
}
