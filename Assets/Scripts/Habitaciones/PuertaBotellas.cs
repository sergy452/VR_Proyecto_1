using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Abre la puerta cuando TODAS las botellas se han caído.
/// Una botella cuenta como caída si se inclina mucho o si baja de la mesa.
/// Reiniciar() cierra la puerta y vuelve a vigilar las botellas (conéctalo al botón).
/// </summary>
public class PuertaBotellas : MonoBehaviour
{
    [Header("Botellas")]
    [Tooltip("Arrastra aquí las botellas. Si la dejas vacía, busca sola los objetos cuyo nombre empiece por 'Botella'.")]
    public List<Transform> botellas = new List<Transform>();
    [Tooltip("Grados de inclinación a partir de los cuales una botella cuenta como caída.")]
    public float anguloCaida = 45f;
    [Tooltip("Metros que tiene que bajar una botella para contar como caída (por ejemplo, al caer de la mesa).")]
    public float alturaCaida = 0.3f;

    [Header("Puerta")]
    [Tooltip("La hoja de la puerta que se mueve. NO puede estar marcada como Static.")]
    public Transform puerta;
    [Tooltip("Grados que gira. Si se abre hacia el lado equivocado, pon -90.")]
    public float anguloApertura = 90f;
    [Tooltip("Segundos que tarda en abrirse o cerrarse.")]
    public float duracion = 1.5f;
    [Tooltip("En qué borde está la bisagra. Si gira por el borde equivocado, cámbialo.")]
    public bool bisagraALaDerecha = false;
    [Tooltip("Opcional: un objeto vacío colocado en la bisagra. Si lo pones, se ignora la opción anterior.")]
    public Transform bisagraManual;

    [Header("Extra")]
    [Tooltip("Por si quieres poner un sonido o un texto cuando se abre la puerta.")]
    public UnityEvent alAbrirse;

    Vector3[] arribaLocal;
    float[] alturaInicial;

    Vector3 puertaPosicion;
    Quaternion puertaRotacion;
    Vector3 bisagraMundo;
    float anguloActual;
    bool abierta;
    float ignorarHasta;
    Coroutine animacion;

    void Start()
    {
        // Si no has puesto botellas, busca en toda la escena (también dentro de prefabs)
        // los objetos con Rigidbody cuyo nombre empiece por "Botella"
        if (botellas.Count == 0)
        {
            foreach (Rigidbody rb in FindObjectsByType<Rigidbody>(FindObjectsSortMode.None))
                if (rb.name.StartsWith("Botella"))
                    botellas.Add(rb.transform);
        }
        if (botellas.Count == 0)
            Debug.LogWarning("PuertaBotellas: no he encontrado botellas. Arrástralas a la lista 'Botellas'.");

        arribaLocal = new Vector3[botellas.Count];
        alturaInicial = new float[botellas.Count];
        for (int i = 0; i < botellas.Count; i++)
        {
            if (botellas[i] == null) continue;
            arribaLocal[i] = Quaternion.Inverse(botellas[i].rotation) * Vector3.up;
            alturaInicial[i] = botellas[i].position.y;
        }

        if (puerta != null)
        {
            puertaPosicion = puerta.position;
            puertaRotacion = puerta.rotation;

            // Calcula la bisagra con el tamaño REAL de la puerta en el mundo:
            // busca el lado más ancho (X o Z) y pone la bisagra en uno de sus bordes.
            Renderer r = puerta.GetComponentInChildren<Renderer>();
            if (r != null)
            {
                Bounds b = r.bounds;
                Vector3 borde = b.center;
                float signo = bisagraALaDerecha ? 1f : -1f;
                if (b.extents.x >= b.extents.z) borde.x += signo * b.extents.x;
                else borde.z += signo * b.extents.z;
                bisagraMundo = borde;
            }
            else
            {
                bisagraMundo = puerta.position;
                Debug.LogWarning("PuertaBotellas: la puerta no tiene Renderer; usa 'Bisagra Manual'.");
            }
        }
        else
        {
            Debug.LogWarning("PuertaBotellas: no has asignado la puerta.");
        }

        ignorarHasta = Time.time + 1f; // dejar que las botellas se asienten al empezar
    }

    void Update()
    {
        if (abierta || botellas.Count == 0 || Time.time < ignorarHasta) return;

        for (int i = 0; i < botellas.Count; i++)
        {
            if (botellas[i] == null) continue;
            if (!EstaCaida(i)) return; // aún queda alguna en pie
        }

        Abrir();
    }

    bool EstaCaida(int i)
    {
        Transform b = botellas[i];
        Vector3 arribaActual = b.rotation * arribaLocal[i];
        bool inclinada = Vector3.Angle(arribaActual, Vector3.up) > anguloCaida;
        bool hundida = b.position.y < alturaInicial[i] - alturaCaida;
        return inclinada || hundida;
    }

    public void Abrir()
    {
        if (abierta) return;
        abierta = true;
        Animar(anguloApertura);
        alAbrirse?.Invoke();
    }

    /// <summary>Cierra la puerta y vuelve a vigilar las botellas. Conéctalo al botón.</summary>
    public void Reiniciar()
    {
        abierta = false;
        ignorarHasta = Time.time + 1f; // dar tiempo a que las botellas vuelvan a su sitio
        Animar(0f);
    }

    void Animar(float objetivo)
    {
        if (puerta == null) return;
        if (animacion != null) StopCoroutine(animacion);
        animacion = StartCoroutine(AnimarRutina(objetivo));
    }

    IEnumerator AnimarRutina(float objetivo)
    {
        float inicio = anguloActual;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / Mathf.Max(0.01f, duracion);
            AplicarAngulo(Mathf.Lerp(inicio, objetivo, Mathf.SmoothStep(0f, 1f, t)));
            yield return null;
        }
        AplicarAngulo(objetivo);
    }

    void AplicarAngulo(float angulo)
    {
        anguloActual = angulo;
        puerta.SetPositionAndRotation(puertaPosicion, puertaRotacion);
        Vector3 bisagra = bisagraManual != null ? bisagraManual.position : bisagraMundo;
        puerta.RotateAround(bisagra, Vector3.up, angulo);
    }
}
