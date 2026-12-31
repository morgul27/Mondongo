using UnityEngine;
using VIDE_Data;

public class PlayerMenuInventory : MonoBehaviour
{
    [SerializeField] Animator panelMenu;
    [SerializeField] bool isOpenInventory = false;

    //para cambiar controles en el futuro
    [SerializeField] KeyCode inventoryKey = KeyCode.I;

    void Start()
    {
        panelMenu.Play("InterfaceAnimatorClose", 0, 1f);
    }

    void Update()
    {
        if (VD.isActive || PasswordTerminal.abierto || PauseMenu.isPaused)
        {
            if (isOpenInventory)
            {
                isOpenInventory = false;
                panelMenu.SetTrigger("Close");
            }
            return;
        }

        if (Input.GetKeyDown(inventoryKey))
        {
            isOpenInventory = !isOpenInventory;
            panelMenu.SetTrigger(isOpenInventory ? "Open" : "Close");
        }
    }
}
