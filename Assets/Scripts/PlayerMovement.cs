using UnityEngine;
using VIDE_Data;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;

    void Update()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 movimiento = new Vector3(x, 0f, z);
        transform.Translate(movimiento * speed * Time.deltaTime);

        if (VD.isActive) return;
    }
}