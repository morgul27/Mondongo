using UnityEngine;
using VIDE_Data;

public class SavePoint : MonoBehaviour
{
    [SerializeField] GameObject aviso; // texto "Pulsa E para guardar"

    bool playerCerca;

    void Start()
    {
        if (aviso != null) aviso.SetActive(false);
    }

    void Update()
    {
        if (!playerCerca) return;

        bool bloqueado = VD.isActive || PasswordTerminal.abierto
                         || PauseMenu.isPaused || TransicionEscena.activa;

        if (aviso != null) aviso.SetActive(!bloqueado);

        if (!bloqueado && Input.GetKeyDown(KeyCode.E))
        {
            if (SaveMenu.Instancia != null) SaveMenu.Instancia.Abrir();
            else Debug.LogError("SavePoint: no hay ningún SaveMenu en esta escena", this);
        }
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