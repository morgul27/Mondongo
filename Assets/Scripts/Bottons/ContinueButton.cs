using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ContinueButton : MonoBehaviour
{
    void Start()
    {
        GetComponent<Button>().interactable = EstadoMundo.hayPartida;
    }
}