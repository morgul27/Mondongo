using UnityEngine;
using VIDE_Data;

public class PauseMenu : MonoBehaviour
{
    public static bool isPaused;

    [SerializeField] GameObject pausePanel;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] //Para llamar automaticamente este metodo al arrancar el juego(supuestamente)
    static void Reiniciar() { isPaused = false; }


    void Start()
    {
        pausePanel.SetActive(false);
        isPaused = false;
    }

    void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape)) return;

        if (VD.isActive || PasswordTerminal.abierto || TransicionEscena.activa) return;
        if (PasswordTerminal.frameCierre == Time.frameCount) return;
        if (SaveMenu.abierto || SaveMenu.frameCierre == Time.frameCount) return;

        if (isPaused) ResumeGame();
        else PauseGame();
    }

    public void PauseGame()
    {
        pausePanel.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;
    }

    public void ResumeGame()
    {
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
    }

    void OnDisable()
    {
        Time.timeScale = 1f;
    }
}
