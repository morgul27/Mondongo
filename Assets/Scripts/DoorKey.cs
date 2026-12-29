using System.Collections;
using TMPro;
using UnityEngine;
using VIDE_Data;

public class DoorKey : MonoBehaviour
{
    [SerializeField] ItemData llaveNecesaria;
    [SerializeField] bool consumirLlave = true;
    [SerializeField] GameObject puerta;
    [SerializeField] GameObject aviso;
    [SerializeField] TMP_Text mensaje;

    bool playerCerca;

    string id;
    bool abierta;


    void Start()
    {
        id = EstadoMundo.CrearId(gameObject);

        if (aviso != null) aviso.SetActive(false);
        if (mensaje != null) mensaje.text = "";

        if (EstadoMundo.puertasAbiertas.Contains(id))
        {
            abierta = true;
            puerta.SetActive(false); // ya estaba abierta
        }
    }

    void Update()
    {
        if (abierta || !playerCerca || VD.isActive || PasswordTerminal.abierto) return;

        if (aviso != null) aviso.SetActive(true);

        if (Input.GetKeyDown(KeyCode.E))
            Intentar();
    }

    void Intentar()
    {
        if (puerta == null)
        {
            Debug.LogError("PuertaConLlave: falta asignar el campo Puerta", this);
            return;
        }

        if (InventaryPlayer.inventaryPlayerInstance.Tiene(llaveNecesaria))
        {
            puerta.SetActive(false); // primero abrir
            abierta = true;
            EstadoMundo.puertasAbiertas.Add(id);
            if (consumirLlave) InventaryPlayer.inventaryPlayerInstance.Quitar(llaveNecesaria);
            if (aviso != null) aviso.SetActive(false);

            StopAllCoroutines();
            StartCoroutine(MostrarMensaje("Has usado la llave"));
        }
        else if (mensaje != null)
        {
            StopAllCoroutines();
            StartCoroutine(MostrarMensaje("Necesitas una llave"));
        }
    }

    IEnumerator MostrarMensaje(string texto)
    {
        mensaje.text = texto;
        yield return new WaitForSecondsRealtime(2f);
        mensaje.text = "";
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerCerca = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        playerCerca = false;
        if (aviso != null) aviso.SetActive(false);
    }
}
