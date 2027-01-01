using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LoadMenu : MonoBehaviour
{
    [SerializeField] GameObject panel;
    [SerializeField] Button[] botonesCargar;   // uno por slot, en orden
    [SerializeField] Button[] botonesBorrar;   // uno por slot, en orden
    [SerializeField] ConfirmPanel confirmar;
    [SerializeField] ContinueButton botonContinuar; // opcional

    void Awake()
    {
        for (int i = 0; i < botonesCargar.Length; i++)
        {
            int slot = i; // copia necesaria para el listener
            botonesCargar[i].onClick.AddListener(() => CargarSlot(slot));
            botonesBorrar[i].onClick.AddListener(() => PedirBorrar(slot));
        }
    }

    void Start()
    {
        panel.SetActive(false);
    }

    void Update()
    {
        if (!panel.activeSelf) return;
        if (ConfirmPanel.abierto || ConfirmPanel.frameCierre == Time.frameCount) return;

        if (Input.GetKeyDown(KeyCode.Escape)) Cerrar();
    }

    public void Abrir()
    {
        panel.SetActive(true);
        Refrescar();
    }

    public void Cerrar() // también sirve para el botón "Volver"
    {
        if (confirmar != null) confirmar.Cancelar();
        panel.SetActive(false);
        if (botonContinuar != null) botonContinuar.Refrescar();
    }

    void CargarSlot(int slot)
    {
        if (TransicionEscena.activa) return;
        SaveSystem.Cargar(slot);
    }

    void PedirBorrar(int slot)
    {
        string pregunta = "¿Borrar el slot " + (slot + 1) + "?\nEsta acción no se puede deshacer.";

        if (confirmar == null) { Borrar(slot); return; }
        confirmar.Mostrar(pregunta, () => Borrar(slot));
    }

    void Borrar(int slot)
    {
        SaveSystem.Borrar(slot);
        Refrescar();
        if (botonContinuar != null) botonContinuar.Refrescar();
    }

    void Refrescar()
    {
        for (int i = 0; i < botonesCargar.Length; i++)
        {
            SaveData d = SaveSystem.LeerInfo(i);
            bool existeArchivo = SaveSystem.HayGuardado(i);

            string texto;
            if (d != null) texto = "Slot " + (i + 1) + "  -  " + d.nombreEscena + "  -  " + d.fecha;
            else if (existeArchivo) texto = "Slot " + (i + 1) + "  -  Archivo dañado";
            else texto = "Slot " + (i + 1) + "  -  Vacío";

            botonesCargar[i].GetComponentInChildren<TMP_Text>().text = texto;
            botonesCargar[i].interactable = d != null;      // solo se carga si es válido
            botonesBorrar[i].interactable = existeArchivo;  // un archivo dañado también se puede borrar
        }
    }
}