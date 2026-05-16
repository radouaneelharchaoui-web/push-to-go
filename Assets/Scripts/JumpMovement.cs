using UnityEngine;

public class JumpMovement : MonoBehaviour {

    Rigidbody2D rb;

	void Start () {
        rb = GetComponent<Rigidbody2D>();
	}

    private void OnCollisionEnter2D(Collision2D collision) {       

        if (collision.gameObject.tag == "Jump") {
            Vector2 velocityModifier = collision.gameObject.GetComponent<JumpObject>().velocityModifier;

            if (velocityModifier.x != 0)
                rb.velocity = new Vector2(velocityModifier.x, rb.velocity.y);

            if (velocityModifier.y != 0)
                rb.velocity = new Vector2(rb.velocity.x, velocityModifier.y);
        }
    }
}
