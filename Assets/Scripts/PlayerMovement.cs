using UnityEngine;
using VIDE_Data;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;

    void Update()
    {
        if (VD.isActive || PasswordTerminal.abierto || TransicionEscena.activa) return;

        float x = Input.GetAxis("Horizontal");
        float y = Input.GetAxis("Vertical");

        Vector3 movimiento = new Vector3(x, y, 0f);
        transform.Translate(movimiento * speed * Time.deltaTime);
    }
}