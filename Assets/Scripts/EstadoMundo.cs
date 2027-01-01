using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class EstadoMundo
{
    public static bool hayPartida;
    public static HashSet<string> puertasAbiertas = new HashSet<string>();
    public static HashSet<string> recogidos = new HashSet<string>(); // movido desde ObjetoRecogible
    public static string spawnDestino = "";

    public static Vector2 posicionPendiente;
    public static bool usarPosicion;


    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reiniciar()
    {
        puertasAbiertas = new HashSet<string>(); // limpia al dar a Play
        recogidos = new HashSet<string>();
        spawnDestino = "";
        hayPartida = false;
    }

    public static void NuevaPartida()
    {
        puertasAbiertas.Clear();
        recogidos.Clear();
        spawnDestino = "";
        InventaryPlayer.Vaciar();
        hayPartida = true;
    }


    // Id automático: escena + nombre + posición
    public static string CrearId(GameObject go)
    {
        Vector3 p = go.transform.position;
        return SceneManager.GetActiveScene().name + "_" + go.name + "_" +
               Mathf.RoundToInt(p.x * 100) + "_" + Mathf.RoundToInt(p.y * 100);
    }
}
