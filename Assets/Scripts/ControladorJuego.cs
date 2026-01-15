using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ControladorJuego : MonoBehaviour
{
    [SerializeField] private float tiempoMax;
    [SerializeField] private Slider slider;
    [SerializeField] private float porcentajeOrbe = 20f;
    public static GameManager Instance;

    private float tiempoActual;
    private bool tiempoActivado = true;

    private void Start()
    {
        ActivarTempotizador();
        slider.value = tiempoMax;
    }

    private void Update()
    {
        if (tiempoActivado)
        {
            Cambiarcontador();
        }
    }

    private void Cambiarcontador()
    {
        tiempoActual -= Time.deltaTime;

        if (tiempoActual >= 0)
        {
            slider.value = tiempoActual;
        }

        if (tiempoActual <= 0)
        {
            Debug.Log("Derrota - tiempo agotado");
            CambiarTemporizador(false);

            if (GameManager.Instance != null)
            {
                GameManager.Instance.GameOver();
            }
        }
    }

    private void CambiarTemporizador(bool estado)
    {
        tiempoActivado = estado;
    }

    public void ActivarTempotizador()
    {
        tiempoActual = tiempoMax;
        slider.maxValue = tiempoMax;
        slider.value = tiempoMax;
        CambiarTemporizador(true);
    }

    public void SumarTiempo()
    {
        float tiempoExtra = tiempoMax * (porcentajeOrbe / 100f);
        tiempoActual += tiempoExtra;

        if (tiempoActual > tiempoMax)
        {
            tiempoActual = tiempoMax;
        }

        slider.value = tiempoActual;
        Debug.Log("Tiempo aumentado");
    }

    public void Tempotizador()
    {
        CambiarTemporizador(false);
    }
}