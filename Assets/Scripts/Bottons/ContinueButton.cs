using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ContinueButton : MonoBehaviour
{
    [SerializeField] LoadMenu menuCargar;

    Button boton;

    void Awake()
    {
        boton = GetComponent<Button>();
    }

    void Start()
    {
        Refrescar();
    }

    public void Refrescar()
    {
        boton.interactable = SaveSystem.HayAlgunGuardado();
    }

    public void Continuar()
    {
        menuCargar.Abrir();
    }
}