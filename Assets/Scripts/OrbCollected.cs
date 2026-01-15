using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class OrbCollected : MonoBehaviour
{
    public GameObject controladorJuego;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log("Orbe recogido");

            controladorJuego.SendMessage("SumarTiempo", SendMessageOptions.DontRequireReceiver);
            Destroy(gameObject);
        }
    }
}
