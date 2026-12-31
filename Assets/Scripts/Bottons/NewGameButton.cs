using UnityEngine;

public class NewGameButton : MonoBehaviour
{
    [SerializeField] int sceneGo; // escena donde empieza el juego

    public void NuevaPartida()
    {
        EstadoMundo.NuevaPartida();
        Time.timeScale = 1f;
        TransicionEscena.CambiarEscena(sceneGo);
    }
}
