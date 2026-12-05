using UnityEngine;
using VIDE_Data;

[RequireComponent(typeof(VIDE_Assign))]

public class NPCInteract : MonoBehaviour
{
    public DialogueManager manager;
    bool playerCerca;

    void Update()
    {
        if (playerCerca && !VD.isActive && Input.GetKeyDown(KeyCode.E))
            manager.StartDialogue(GetComponent<VIDE_Assign>());
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) playerCerca = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) playerCerca = false;
    }
}