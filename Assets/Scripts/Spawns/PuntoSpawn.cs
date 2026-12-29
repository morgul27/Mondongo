using UnityEngine;

public class PuntoSpawn : MonoBehaviour
{
    public string id; // por ejemplo "A" o "B"

    void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, 0.3f); // visible en la Scene
    }
}
