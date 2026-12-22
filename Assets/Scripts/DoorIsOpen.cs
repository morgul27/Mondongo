using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using VIDE_Data;

public class DoorIsOpen : MonoBehaviour
{
    [Header("Escena")]
    [SerializeField] int sceneIndex;

    [Header("Llave (opcional)")]
    [SerializeField] bool necesitaLlave = true;
    [SerializeField] ItemData llaveNecesaria;
    [SerializeField] bool consumirLlave = true;

    [Header("Estado")]
    [SerializeField] bool isOpen;

    [Header("Interfaz")]
    [SerializeField] GameObject avisoE;
    [SerializeField] TMP_Text mensajeFaltaLLave;

    [Header("Visual (opcional)")]
    [SerializeField] GameObject objetoCerrado;
    [SerializeField] GameObject objetoAbierto;

    bool playerCerca;

    void Start()
    {
        if (!necesitaLlave) isOpen = true;

        if (avisoE != null) avisoE.SetActive(false);
        if (mensajeFaltaLLave != null) mensajeFaltaLLave.text = "";
        ActualizarVisual();
    }


    void Update()
    {
        if (!playerCerca || VD.isActive || PasswordTerminal.abierto) return;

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
        SceneManager.LoadScene(sceneIndex);
    }

    void ActualizarVisual()
    {
        if (objetoCerrado != null) objetoCerrado.SetActive(!isOpen);
        if (objetoAbierto != null) objetoAbierto.SetActive(isOpen);
    }

    void MostrarMensaje(string texto)
    {
        if (mensajeFaltaLLave == null) return;
        StopAllCoroutines();
        StartCoroutine(MensajeTemporal(texto));
    }

    IEnumerator MensajeTemporal(string texto)
    {
        mensajeFaltaLLave.text = texto;
        yield return new WaitForSecondsRealtime(2f);
        mensajeFaltaLLave.text = "";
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
