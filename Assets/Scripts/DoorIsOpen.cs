using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using VIDE_Data;

public class DoorIsOpen : MonoBehaviour
{
    [Header("Escena")]
    [SerializeField] int sceneIndex;
    [SerializeField] string spawnDestino; // id del spawn del punto donde apareces en la escena nueva

    [Header("Llave (opcional)")]
    [SerializeField] bool necesitaLlave = true;
    [SerializeField] ItemData llaveNecesaria;
    [SerializeField] bool consumirLlave = true;

    [Header("Estado")]
    [SerializeField] bool isOpen;

    [Header("Interfaz")]
    [SerializeField] GameObject avisoE;
    [SerializeField] TMP_Text mensajeFaltaLlave;

    [Header("Visual (opcional)")]
    [SerializeField] GameObject objetoCerrado;
    [SerializeField] GameObject objetoAbierto;

    bool playerCerca;

    string id;

    void Start()
    {
        id = EstadoMundo.CrearId(gameObject);

        if (!necesitaLlave || EstadoMundo.puertasAbiertas.Contains(id)) 
            isOpen = true;

        if (avisoE != null) avisoE.SetActive(false);
        if (mensajeFaltaLlave != null) mensajeFaltaLlave.text = "";
        ActualizarVisual();
    }


    void Update()
    {
        if (TransicionEscena.activa) return;

        if (!playerCerca || VD.isActive || PasswordTerminal.abierto || PauseMenu.isPaused) return;

        if (avisoE != null) avisoE.SetActive(true);

        if (Input.GetKeyDown(KeyCode.E))
            Interactuar();
    }

    void Interactuar()
    {
        // Puerta cerrada: intentar abrirla
        if (!isOpen)
        {
            if (InventaryPlayer.inventaryPlayerInstance.Tiene(llaveNecesaria))
            {
                if (consumirLlave) InventaryPlayer.inventaryPlayerInstance.Quitar(llaveNecesaria);
                isOpen = true;
                EstadoMundo.puertasAbiertas.Add(id);
                ActualizarVisual();
                MostrarMensaje("Has usado la llave");
            }
            else
            {
                MostrarMensaje("Necesitas una llave");
            }
            return;
        }

        // Puerta abierta: cambiar de escena
        if (avisoE != null) avisoE.SetActive(false);
        EstadoMundo.spawnDestino = spawnDestino;
        TransicionEscena.CambiarEscena(sceneIndex);
    }

    void ActualizarVisual()
    {
        if (objetoCerrado != null) objetoCerrado.SetActive(!isOpen);
        if (objetoAbierto != null) objetoAbierto.SetActive(isOpen);
    }

    void MostrarMensaje(string texto)
    {
        if (mensajeFaltaLlave == null) return;
        StopAllCoroutines();
        StartCoroutine(MensajeTemporal(texto));
    }

    IEnumerator MensajeTemporal(string texto)
    {
        mensajeFaltaLlave.text = texto;
        yield return new WaitForSecondsRealtime(2f);
        mensajeFaltaLlave.text = "";
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerCerca = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        playerCerca = false;
        if (avisoE != null) avisoE.SetActive(false);
    }
}
