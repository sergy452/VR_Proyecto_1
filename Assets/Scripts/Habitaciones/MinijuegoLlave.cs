using System.Collections;
using UnityEngine;

public class MinijuegoLlave : MonoBehaviour
{
    [Header("Elementos minijuego")]
    public GameObject[] cubiletes;
    public GameObject llave;
    public GameObject boton;
    bool cubileteSubido;

    [Header("Puerta")]
    [Tooltip("La hoja de la puerta que se mueve. NO puede estar marcada como Static.")]
    public Transform puerta;
    [Tooltip("Metros que se desliza en el eje Z. Si se abre hacia el lado equivocado, pon un valor negativo.")]
    public float distanciaApertura = 1.5f;
    [Tooltip("Marcado: desliza en el eje Z local de la puerta. Desmarcado: en el eje Z del mundo.")]
    public bool ejeZLocal = false;
    [Tooltip("Segundos que tarda en abrirse.")]
    public float duracion = 1.5f;

    Vector3 puertaPosicionCerrada;
    Vector3 puertaPosicionAbierta;
    bool abierta;
    bool puertaTerminada;
    Coroutine animacion;

    void Start()
    {
        cubileteSubido = false;

        if (puerta != null)
            puertaPosicionCerrada = puerta.position;
        else
            Debug.LogWarning("MinijuegoLlave: no has asignado la puerta.");
    }

    public void IniciarMinijuego()
    {
        if (!cubileteSubido)
        {
            StartCoroutine(MinijuegoCubiletes());
            cubileteSubido = true;
        }

        AbrirPuerta();
    }

    public void AbrirPuerta()
    {
        if (abierta || puerta == null) return;
        abierta = true;
        if (animacion != null) StopCoroutine(animacion);
        animacion = StartCoroutine(AnimarPuerta());
    }

    // Desliza la puerta en el eje Z (como una puerta japonesa), sin girarla.
    IEnumerator AnimarPuerta()
    {
        Vector3 eje = ejeZLocal ? puerta.forward : Vector3.forward;
        Vector3 inicio = puerta.position;
        Vector3 final = puertaPosicionCerrada + eje * distanciaApertura;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / Mathf.Max(0.01f, duracion);
            puerta.position = Vector3.Lerp(inicio, final, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }
        puerta.position = final;
        puertaPosicionAbierta = final;
        puertaTerminada = true;
    }

    // Una vez abierta, la puerta se queda abierta pase lo que pase:
    // si otro script o la física la mueve, aquí se vuelve a dejar en su sitio.
    void LateUpdate()
    {
        if (puertaTerminada && puerta != null)
            puerta.position = puertaPosicionAbierta;
    }

    public IEnumerator MinijuegoCubiletes()
    {
        int cubileteElegido = Random.Range(0, cubiletes.Length);
        llave.transform.SetParent(cubiletes[cubileteElegido].transform);
        llave.transform.localPosition = new Vector3(0f, -0.7f, 0f);
        Debug.Log("Cubilete elegido: " + cubileteElegido);
        llave.transform.SetParent(null);

        Vector3[] posicionCubiletesInicial = new Vector3[cubiletes.Length];
        Vector3[] posicionCubiletesFinal = new Vector3[cubiletes.Length];

        for (int i = 0; i < cubiletes.Length; i++)
        {
            posicionCubiletesInicial[i] = new Vector3(cubiletes[i].transform.position.x, cubiletes[i].transform.position.y, cubiletes[i].transform.position.z);
            posicionCubiletesFinal[i] = new Vector3(cubiletes[i].transform.position.x, cubiletes[i].transform.position.y + 0.75f, cubiletes[i].transform.position.z);
        }

        while (Vector3.Distance(cubiletes[cubileteElegido].transform.position, posicionCubiletesFinal[cubileteElegido]) > 0.01f) // Los cubiletes muestran dónde está la llave
        {
            cubiletes[cubileteElegido].transform.position = Vector3.MoveTowards(cubiletes[cubileteElegido].transform.position, posicionCubiletesFinal[cubileteElegido], 1f * Time.deltaTime);
            yield return null;
        }

        yield return null;
    }
}