using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TransicionEscena : MonoBehaviour
{
    public static TransicionEscena Instancia;
    public static bool activa;

    [SerializeField] CanvasGroup fade;
    [SerializeField] float duracionSalida = 1.5f;
    [SerializeField] float duracionEntrada = 1f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reiniciar() { Instancia = null; activa = false; }

    void Awake()
    {
        Instancia = this;
        fade.alpha = 1f;               // la escena empieza en negro
        fade.blocksRaycasts = true;
    }

    IEnumerator Start()
    {
        activa = true;
        yield return null;             // deja que GestorSpawn coloque al jugador
        yield return Fundido(1f, 0f, duracionEntrada);
        fade.blocksRaycasts = false;
        activa = false;
    }

    // Desde código (puertas)
    public static void CambiarEscena(int indice)
    {
        if (Instancia == null) { SceneManager.LoadScene(indice); return; }
        if (activa) return;
        Instancia.StartCoroutine(Instancia.Salir(indice));
    }

    // Desde un botón del menú (los botones no pueden llamar a métodos static)
    public void CambiarEscenaDesdeBoton(int indice)
    {
        CambiarEscena(indice);
    }

    IEnumerator Salir(int indice)
    {
        activa = true;
        fade.blocksRaycasts = true;
        yield return Fundido(0f, 1f, duracionSalida);
        SceneManager.LoadScene(indice);
    }

    IEnumerator Fundido(float desde, float hasta, float duracion)
    {
        float t = 0f;
        while (t < duracion)
        {
            t += Time.unscaledDeltaTime;
            fade.alpha = Mathf.Lerp(desde, hasta, t / duracion);
            yield return null;
        }
        fade.alpha = hasta;
    }
}