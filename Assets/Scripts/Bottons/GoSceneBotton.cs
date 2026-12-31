using UnityEngine;
using UnityEngine.SceneManagement;

public class GoSceneBotton : MonoBehaviour
{
    [SerializeField] int sceneGo;

    public void GoScene()
    {
        TransicionEscena.CambiarEscena(sceneGo);
        Time.timeScale = 1f;
    }
}
