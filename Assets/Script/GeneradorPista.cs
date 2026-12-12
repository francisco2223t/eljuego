using System.Collections.Generic;
using UnityEngine;

public class GeneradorPista : MonoBehaviour
{
    [SerializeField] private Transform jugador;
    [SerializeField] private Transform tramoInicial;
    [SerializeField] private GameObject prefabTramo;
    [SerializeField, Min(1f)] private float distanciaAdelante = 120f;
    [SerializeField, Min(1f)] private float distanciaBorrar = 60f;

    private struct Tramo
    {
        public GameObject objeto;
        public float finZ;
    }

    private readonly Queue<Tramo> tramosGenerados = new();
    private float siguienteZ;

    private void Start()
    {
        if (jugador == null || tramoInicial == null || prefabTramo == null)
        {
            Debug.LogWarning("Revisa los campos de GeneradorPista en el Inspector.", this);
            enabled = false;
            return;
        }

        siguienteZ = Limites(tramoInicial.gameObject).max.z;
    }

    private void Update()
    {
        while (siguienteZ - jugador.position.z < distanciaAdelante)
            CrearTramo();

        while (tramosGenerados.Count > 0 &&
               jugador.position.z - tramosGenerados.Peek().finZ > distanciaBorrar)
        {
            Destroy(tramosGenerados.Dequeue().objeto);
        }
    }

    private void CrearTramo()
    {
        Vector3 pos = new Vector3(tramoInicial.position.x, tramoInicial.position.y, siguienteZ);
        GameObject t = Instantiate(prefabTramo, pos, tramoInicial.rotation);

        // Alinear el inicio real del tramo con el final del anterior
        Bounds b = Limites(t);
        t.transform.position += new Vector3(0f, 0f, siguienteZ - b.min.z);

        b = Limites(t);
        siguienteZ = b.max.z;

        tramosGenerados.Enqueue(new Tramo { objeto = t, finZ = b.max.z });
    }

    private Bounds Limites(GameObject go)
    {
        var renderers = go.GetComponentsInChildren<Renderer>();
        if (renderers.Length > 0)
        {
            Bounds b = renderers[0].bounds;
            foreach (var r in renderers) b.Encapsulate(r.bounds);
            return b;
        }

        var colliders = go.GetComponentsInChildren<Collider>();
        Bounds bc = colliders[0].bounds;
        foreach (var c in colliders) bc.Encapsulate(c.bounds);
        return bc;
    }
}