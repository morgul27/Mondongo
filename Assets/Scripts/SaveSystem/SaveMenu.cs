using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SaveMenu : MonoBehaviour
{
    public static SaveMenu Instancia;
    public static bool abierto;
    public static int frameCierre = -1;

    [SerializeField] GameObject panel;
    [SerializeField] Button[] botonesSlot;   // un botón por slot, en orden
    [SerializeField] TMP_Text mensaje;       // "Partida guardada"
    [SerializeField] ConfirmPanel confirmar; // el panel de confirmación de esta escena

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reiniciar() { Instancia = null; abierto = false; frameCierre = -1; }

    void Awake()
    {
        Instancia = this;

        for (int i = 0; i < botonesSlot.Length; i++)
        {
            int slot = i;
            botonesSlot[i].onClick.AddListener(() => PedirGuardar(slot));
        }
    }

    void Start()
    {
        panel.SetActive(false);
        if (mensaje != null) mensaje.text = "";
    }

    void Update()
    {
        if (!abierto) return;
        if (ConfirmPanel.abierto || ConfirmPanel.frameCierre == Time.frameCount) return;

        if (Input.GetKeyDown(KeyCode.Escape)) Cerrar();
    }

    public void Abrir()
    {
        abierto = true;
        PauseMenu.isPaused = true;
        Time.timeScale = 0f;

        panel.SetActive(true);
        if (mensaje != null) mensaje.text = "";
        RefrescarSlots();
    }

    public void Cerrar() // también sirve para un botón "Cerrar"
    {
        if (!abierto) return;

        if (confirmar != null) confirmar.Cancelar();

        frameCierre = Time.frameCount;
        abierto = false;
        PauseMenu.isPaused = false;
        Time.timeScale = 1f;
        panel.SetActive(false);
    }

    void PedirGuardar(int slot)
    {
        // Slot vacío: se guarda directamente. Ocupado: se pregunta antes.
        if (SaveSystem.HayGuardado(slot) && confirmar != null)
        {
            confirmar.Mostrar("¿Sobrescribir el slot " + (slot + 1) + "?",
                              () => GuardarEn(slot));
        }
        else
        {
            GuardarEn(slot);
        }
    }

    void GuardarEn(int slot)
    {
        SaveSystem.Guardar(slot);
        RefrescarSlots();

        if (mensaje != null)
        {
            StopAllCoroutines();
            StartCoroutine(MostrarMensaje("Partida guardada en el slot " + (slot + 1)));
        }
    }

    void RefrescarSlots()
    {
        for (int i = 0; i < botonesSlot.Length; i++)
        {
            SaveData d = SaveSystem.LeerInfo(i);
            string texto = d == null
                ? "Slot " + (i + 1) + "  -  Vacío"
                : "Slot " + (i + 1) + "  -  " + d.nombreEscena + "  -  " + d.fecha;

            botonesSlot[i].GetComponentInChildren<TMP_Text>().text = texto;
        }
    }

    IEnumerator MostrarMensaje(string texto)
    {
        mensaje.text = texto;
        yield return new WaitForSecondsRealtime(2f);
        mensaje.text = "";
    }

    void OnDestroy()
    {
        if (Instancia == this && abierto)
        {
            abierto = false;
            PauseMenu.isPaused = false;
            Time.timeScale = 1f;
        }
    }
}