using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using VIDE_Data;

public class ObjetoRecogible : MonoBehaviour
{
    [SerializeField] ItemData item;
    [SerializeField] GameObject aviso;

    static HashSet<string> recogidos = new HashSet<string>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reiniciar()
    {
        recogidos = new HashSet<string>();
    }

    string id;
    bool playerCerca;

    void Awake()
    {
        // Id automático: escena + nombre + posición
        Vector3 p = transform.position;
        id = SceneManager.GetActiveScene().name + "_" + gameObject.name + "_" +
             Mathf.RoundToInt(p.x * 100) + "_" + Mathf.RoundToInt(p.y * 100);
    }

    void Start()
    {
        if (EstadoMundo.recogidos.Contains(id))
        {
            Destroy(gameObject); // ya lo cogiste antes: no aparece
            return;
        }
        if (aviso != null) aviso.SetActive(false);
    }

    void Update()
    {
        if (!playerCerca || VD.isActive || PasswordTerminal.abierto || PauseMenu.isPaused) return;

        if (aviso != null) aviso.SetActive(true);

        if (Input.GetKeyDown(KeyCode.E))
            Recoger();
    }

    void Recoger()
    {
        if (!InventaryPlayer.inventaryPlayerInstance.Agregar(item)) return; // inventario lleno

        EstadoMundo.recogidos.Add(id);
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