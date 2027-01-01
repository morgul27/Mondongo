using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ConfirmPanel : MonoBehaviour
{
    public static bool abierto;
    public static int frameCierre = -1;

    [SerializeField] GameObject panel;
    [SerializeField] TMP_Text texto;
    [SerializeField] Button botonSi;
    [SerializeField] Button botonNo;

    System.Action alConfirmar;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reiniciar() { abierto = false; frameCierre = -1; }

    void Awake()
    {
        botonSi.onClick.AddListener(Confirmar);
        botonNo.onClick.AddListener(Cancelar);
    }

    void Start()
    {
        panel.SetActive(false);
    }

    void Update()
    {
        if (panel.activeSelf && Input.GetKeyDown(KeyCode.Escape)) Cancelar();
    }

    public void Mostrar(string mensaje, System.Action accion)
    {
        texto.text = mensaje;
        alConfirmar = accion;
        abierto = true;
        panel.SetActive(true);
    }

    void Confirmar()
    {
        System.Action accion = alConfirmar;
        Cerrar();
        if (accion != null) accion();
    }

    public void Cancelar()
    {
        if (!panel.activeSelf) return;
        Cerrar();
    }

    void Cerrar()
    {
        alConfirmar = null;
        abierto = false;
        frameCierre = Time.frameCount;
        panel.SetActive(false);
    }

    void OnDestroy()
    {
        abierto = false; // por si cambias de escena con el panel abierto
    }
}