using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class AIDefense : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private Collider2D col;
    private Rigidbody2D rb;

    public float speed = 2f;
    private float waitTime;

    public Transform[] moveSpots;
    public float starWaitTime = 2f;

    private int i = 0;
    private bool muerto = false;

    void Start()
    {
        waitTime = starWaitTime;

        spriteRenderer = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
        rb = GetComponent<Rigidbody2D>();

        if (moveSpots == null || moveSpots.Length == 0)
        {
            Debug.LogError("moveSpots está vacío. Asigna puntos en el Inspector.");
        }
    }

    void Update()
    {
        if (muerto) return;
        if (moveSpots == null || moveSpots.Length == 0) return;

        // Movimiento
        transform.position = Vector2.MoveTowards(
            transform.position,
            moveSpots[i].position,
            speed * Time.deltaTime
        );

        // ORIENTACIÓN CORREGIDA
        if (spriteRenderer != null)
        {
            if (moveSpots[i].position.x < transform.position.x)
                spriteRenderer.flipX = true;   // izquierda
            else
                spriteRenderer.flipX = false;  // derecha
        }

        float distancia = Vector2.Distance(transform.position, moveSpots[i].position);

        if (distancia < 0.1f)
        {
            if (waitTime <= 0)
            {
                i = (i + 1) % moveSpots.Length;
                waitTime = starWaitTime;
            }
            else
            {
                waitTime -= Time.deltaTime;
            }
        }
    }

    public void Morir()
    {
        muerto = true;

        if (col != null)
            col.enabled = false;

        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.simulated = false; // 🔥 ESTO ES LA CLAVE
        }

        Debug.Log("IA Defense muerta");
    }
}


