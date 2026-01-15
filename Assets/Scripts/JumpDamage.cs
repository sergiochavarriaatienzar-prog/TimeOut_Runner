using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JumpDamage : MonoBehaviour
{
    public float jumpForce = 5f;
    public int lifes = 1;

    private SpriteRenderer spriteRenderer;
    private Collider2D col;

    private bool muerto = false;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (muerto) return;

        if (collision.CompareTag("Player"))
        {
            Rigidbody2D rb = collision.GetComponent<Rigidbody2D>();
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);

            LoseLife();
        }
    }

    void LoseLife()
    {
        lifes--;

        if (lifes <= 0)
        {
            muerto = true;

            if (col != null)
                col.enabled = false;

            if (spriteRenderer != null)
                spriteRenderer.enabled = false;

            Invoke(nameof(EnemyDie), 0.2f);
        }
    }

    void EnemyDie()
    {
        Destroy(gameObject);
    }
}


