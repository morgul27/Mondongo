using UnityEngine;
using VIDE_Data;

public class ObjetoRecogible : MonoBehaviour
{
    [SerializeField] ItemData item;
    [SerializeField] GameObject aviso;

    bool playerCerca;

    void Start()
    {
        if (aviso != null) aviso.SetActive(false);
    }

    void Update()
    {
        if (!playerCerca || VD.isActive || PasswordTerminal.abierto) return;

        if (aviso != null) aviso.SetActive(true);

        if (Input.GetKeyDown(KeyCode.E))
            Recoger();
    }

    void Recoger()
    {
        InventaryPlayer.inventaryPlayerInstance.Agregar(item);
        if (aviso != null) aviso.SetActive(false);
        Destroy(gameObject);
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