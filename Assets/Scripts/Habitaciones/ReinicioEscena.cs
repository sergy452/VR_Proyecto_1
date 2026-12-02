using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

/// <summary>
/// Al llamar a Reiniciar() (desde el botón) devuelve a su sitio inicial
/// todos los objetos de la lista (armas, botellas...).
/// Si están cogidos con la mano, primero se sueltan.
/// </summary>
public class ReinicioEscena : MonoBehaviour
{
    [Tooltip("Arrastra aquí las armas y las botellas.")]
    public List<GameObject> objetos = new List<GameObject>();

    [Tooltip("Opcional: etiqueta (Tag) de las balas para borrarlas al reiniciar. Déjalo vacío si no hace falta.")]
    public string etiquetaProyectiles = "";

    [Tooltip("Si lo marcas, en vez de mover los objetos se recarga la escena entera (también vuelves tú al inicio).")]
    public bool recargarEscenaEntera = false;

    class Estado
    {
        public Transform t;
        public Vector3 posicion;
        public Quaternion rotacion;
        public Rigidbody rb;
        public XRGrabInteractable agarrable;
    }

    readonly List<Estado> estados = new List<Estado>();

    void Start()
    {
        foreach (GameObject go in objetos)
        {
            if (go == null) continue;
            estados.Add(new Estado
            {
                t = go.transform,
                posicion = go.transform.position,
                rotacion = go.transform.rotation,
                rb = go.GetComponent<Rigidbody>(),
                agarrable = go.GetComponent<XRGrabInteractable>()
            });
        }
    }

    public void Reiniciar()
    {
        if (recargarEscenaEntera)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }
        StartCoroutine(ReiniciarRutina());
    }

    IEnumerator ReiniciarRutina()
    {
        // 1. Soltar lo que tengas en las manos
        bool habiaAlgoCogido = false;
        foreach (Estado e in estados)
        {
            if (e.agarrable != null && e.agarrable.isSelected && e.agarrable.interactionManager != null)
            {
                e.agarrable.interactionManager.CancelInteractableSelection((IXRSelectInteractable)e.agarrable);
                habiaAlgoCogido = true;
            }
        }
        if (habiaAlgoCogido) yield return new WaitForFixedUpdate();

        // 2. Devolver cada objeto a su sitio y pararlo
        foreach (Estado e in estados)
        {
            if (e.t == null) continue;

            if (e.rb != null)
            {
                if (!e.rb.isKinematic)
                {
                    e.rb.linearVelocity = Vector3.zero;
                    e.rb.angularVelocity = Vector3.zero;
                }
                e.rb.position = e.posicion;
                e.rb.rotation = e.rotacion;
            }
            e.t.SetPositionAndRotation(e.posicion, e.rotacion);
        }

        // 3. Borrar balas sueltas (opcional)
        if (!string.IsNullOrEmpty(etiquetaProyectiles))
        {
            try
            {
                foreach (GameObject bala in GameObject.FindGameObjectsWithTag(etiquetaProyectiles))
                    Destroy(bala);
            }
            catch (UnityException)
            {
                Debug.LogWarning("La etiqueta '" + etiquetaProyectiles + "' no existe. Créala en Tags & Layers.");
            }
        }
    }
}
