using UnityEngine;

public class GestorSpawn : MonoBehaviour
{
    [SerializeField] string spawnPorDefecto; // para cuando empiezas la escena directamente

    void Start()
    {
        GameObject jugador = GameObject.FindWithTag("Player");
        if (jugador == null) return;

        if (EstadoMundo.usarPosicion)
        {
            jugador.transform.position = EstadoMundo.posicionPendiente;
            EstadoMundo.usarPosicion = false;
            EstadoMundo.spawnDestino = "";
            return;
        }

        string destino = string.IsNullOrEmpty(EstadoMundo.spawnDestino)
            ? spawnPorDefecto
            : EstadoMundo.spawnDestino;

        EstadoMundo.spawnDestino = "";

        if (string.IsNullOrEmpty(destino)) return;

        foreach (PuntoSpawn p in FindObjectsByType<PuntoSpawn>(FindObjectsSortMode.None))
        {
            if (p.id == destino)
            {
                jugador.transform.position = p.transform.position;
                return;
            }
        }

        Debug.LogWarning("No hay ningún PuntoSpawn con id '" + destino + "' en esta escena");
    }
}