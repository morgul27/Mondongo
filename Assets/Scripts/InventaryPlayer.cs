using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventaryPlayer : MonoBehaviour
{
    public static InventaryPlayer inventaryPlayerInstance;


    List<GameObject> slotsCreados = new List<GameObject>();

    [SerializeField] Transform contenedor;
    [SerializeField] Image slotPrefab;

    [SerializeField] Image[] slots;          // los Image que ya tienes, en orden
    [SerializeField] Sprite spriteVacio;     // opcional: lo que se ve en un slot sin objeto
    static List<ItemData> objetos = new List<ItemData>();

    void Awake()
    {
        inventaryPlayerInstance = this;
    }

    void Start()
    {
        Refrescar();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ReiniciarAlEmpezar()
    {
        objetos = new List<ItemData>();
    }


    public bool Agregar(ItemData item)
    {
        if (objetos.Count >= slots.Length)
        {
            Debug.LogWarning("Inventario lleno");
            return false;
        }

        objetos.Add(item);
        Refrescar();
        return true;
    }

    public bool Tiene(ItemData item)
    {
        return objetos.Contains(item);
    }

    public void Quitar(ItemData item)
    {
        objetos.Remove(item);
        Refrescar();
    }

    void Refrescar()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (i < objetos.Count)
            {
                slots[i].sprite = objetos[i].icono;
                slots[i].enabled = true;
            }
            else if (spriteVacio != null)
            {
                slots[i].sprite = spriteVacio;
                slots[i].enabled = true;
            }
            else
            {
                slots[i].sprite = null;
                slots[i].enabled = false;
            }
        }
    }

    public static void Vaciar()
    {
        objetos.Clear();
    }


    //Para cargar partida
    public static List<string> ObtenerIds()
    {
        List<string> ids = new List<string>();
        foreach (ItemData o in objetos) ids.Add(o.name);
        return ids;
    }

    public static void Restaurar(List<string> ids)
    {
        objetos.Clear();
        ItemData[] todos = Resources.LoadAll<ItemData>("Items");

        foreach (string id in ids)
            foreach (ItemData it in todos)
                if (it.name == id) { objetos.Add(it); break; }
    }
}
