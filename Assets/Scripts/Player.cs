using UnityEngine;

public class Player : MonoBehaviour {

    public float velocity, maxSpeed;
    Rigidbody2D rb;

    public bool isSpeeding;

    public SpriteRenderer spriteRenderer;


    void Start() {
        rb = GetComponent<Rigidbody2D>();

        FindObjectOfType<GameUi>().player = this;

        spriteRenderer.sprite = SkinManager._instance.GetSkin().skinImage.sprite;
        spriteRenderer.transform.localPosition = SkinManager._instance.GetSkin().offset;
    }

    void Update() {
        if (isSpeeding) {
            AddSpeed();
        }
    }

    void AddSpeed() {
        if (rb.velocity.x > maxSpeed) return;
        rb.velocity += Vector2.right * velocity;
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.tag == "Respawn") {
            GameUi._instance.RestartLevel();
        }
        if (collision.tag == "Death") {
            GameUi._instance.RestartLevel();
        }

    }

    private void OnCollisionEnter2D(Collision2D collision) {
        if (collision.gameObject.tag == "Death") {
            GameUi._instance.RestartLevel();
        }

        if (collision.gameObject.tag == "Jump") {
            Vector2 velocityModifier = collision.gameObject.GetComponent<JumpObject>().velocityModifier;

            if (velocityModifier.x != 0)
                rb.velocity = new Vector2(velocityModifier.x, rb.velocity.y);

            if (velocityModifier.y != 0)
                rb.velocity = new Vector2(rb.velocity.x, velocityModifier.y);
        }
    }

}
