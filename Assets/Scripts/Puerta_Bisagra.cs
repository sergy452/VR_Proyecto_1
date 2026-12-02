
using System.Collections;
using UnityEngine;

public class Puerta_Bisagra : MonoBehaviour
{
    [Header("Configuración de la puerta")]
    [SerializeField] private float anguloApertura = 90f;
    [SerializeField] private float duracion = 1.5f;

    [Header("Sonido")]
    [SerializeField] private AudioSource sonidoApertura;

    private bool abierta = false;
    private bool girando = false;

    public void Abrir()
    {
        if (abierta || girando)
            return;

        abierta = true;

        if (sonidoApertura != null)
        {
            sonidoApertura.Play();
        }

        StartCoroutine(Girar());
    }

    private IEnumerator Girar()
    {
        girando = true;

        Quaternion inicio = transform.localRotation;

        Quaternion fin = inicio * Quaternion.Euler(
            0f,
            anguloApertura,
            0f
        );

        float tiempo = 0f;

        while (tiempo < duracion)
        {
            tiempo += Time.deltaTime;

            float progreso = Mathf.Clamp01(tiempo / duracion);

            transform.localRotation = Quaternion.Slerp(
                inicio,
                fin,
                progreso
            );

            yield return null;
        }

        transform.localRotation = fin;

        girando = false;
    }
}
