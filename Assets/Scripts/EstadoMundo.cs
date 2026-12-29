using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class EstadoMundo
{
    public static HashSet<string> puertasAbiertas = new HashSet<string>();
    public static string spawnDestino = "";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reiniciar()
    {
        puertasAbiertas = new HashSet<string>(); // limpia al dar a Play
        spawnDestino = "";
    }

    // Id automático: escena + nombre + posición
    public static string CrearId(GameObject go)
    {
        Vector3 p = go.transform.position;
        return SceneManager.GetActiveScene().name + "_" + go.name + "_" +
               Mathf.RoundToInt(p.x * 100) + "_" + Mathf.RoundToInt(p.y * 100);
    }
}
