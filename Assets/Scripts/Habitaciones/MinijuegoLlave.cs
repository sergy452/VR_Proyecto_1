using System.Collections;
using UnityEngine;

public class MinijuegoLlave : MonoBehaviour
{
    [Header("Elementos minijuego")]
    public GameObject[] cubiletes;
    public GameObject llave;
    public GameObject boton;
    bool cubileteSubido;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cubileteSubido = false;
    }

    public void IniciarMinijuego()
    {
        if (!cubileteSubido)
        {
            StartCoroutine(MinijuegoCubiletes());
            cubileteSubido = true;
        }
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

    // Update is called once per frame
    void Update()
    {
        
    }
}
