using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using VIDE_Data;

public class PasswordTerminal : MonoBehaviour
{
    public static bool abierto;

    public static int frameCierre = -1;

    [Header("Contraseña")]
    [SerializeField] string clave = "contraseña";
    [SerializeField] bool distinguirMayusculas = false;

    [Header("Interfaz")]
    [SerializeField] GameObject EPulseText;
    [SerializeField] GameObject panel;       // PasswordPanel
    [SerializeField] TMP_InputField campo;
    [SerializeField] TMP_Text mensaje;

    [Header("Al acertar")]
    public UnityEvent alAcertar;

    bool playerCerca;
    bool esteAbierto;

    void Awake()
    {
        campo.onSubmit.AddListener(Comprobar);
    }

    void Start()
    {
        if (EPulseText != null) EPulseText.SetActive(false);
        panel.SetActive(false);
    }

    void Update()
    {
        // Si este terminal está abierto, solo escucha Escape
        if (esteAbierto)
        {
            if (Input.GetKeyDown(KeyCode.Escape)) Cerrar();
            return;
        }

        if (abierto || VD.isActive || PauseMenu.isPaused) return;

        if (playerCerca)
        {
            if (EPulseText != null) EPulseText.SetActive(true);
            if (Input.GetKeyDown(KeyCode.E)) Abrir();
        }
    }

    void Abrir()
    {
        esteAbierto = true;
        abierto = true;

        if (EPulseText != null) EPulseText.SetActive(false);
        panel.SetActive(true);
        campo.text = "";
        mensaje.text = "";

        StartCoroutine(Enfocar());
    }

    IEnumerator Enfocar()
    {
        // Esperamos un frame para que la "E" con la que se abre no se escriba en el campo
        yield return null;
        campo.ActivateInputField();
    }

    void Comprobar(string texto)
    {
        System.StringComparison comparacion = distinguirMayusculas
            ? System.StringComparison.Ordinal
            : System.StringComparison.OrdinalIgnoreCase;

        if (string.Equals(texto, clave, comparacion))
        {
            mensaje.color = Color.green;
            mensaje.text = "Contraseña correcta";
            campo.interactable = false;
            alAcertar.Invoke();
            StartCoroutine(CerrarTrasEspera(1f));
        }
        else
        {
            mensaje.color = Color.red;
            mensaje.text = "Contraseña incorrecta";
            campo.text = "";
            campo.ActivateInputField(); // Enter quita el foco, lo recuperamos
        }
    }

    IEnumerator CerrarTrasEspera(float segundos)
    {
        yield return new WaitForSecondsRealtime(segundos);
        campo.interactable = true;
        Cerrar();
    }

    void Cerrar()
    {
        frameCierre = Time.frameCount;
        campo.DeactivateInputField();
        panel.SetActive(false);
        esteAbierto = false;
        abierto = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerCerca = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        playerCerca = false;
        if (EPulseText != null) EPulseText.SetActive(false);
    }

    void OnDisable()
    {
        if (esteAbierto) abierto = false;
    }
}
