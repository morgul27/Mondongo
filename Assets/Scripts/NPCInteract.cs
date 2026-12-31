using UnityEngine;
using VIDE_Data;

[RequireComponent(typeof(VIDE_Assign))]

public class NPCInteract : MonoBehaviour
{
    public DialogueManager manager;
    [SerializeField] GameObject EPulseText;

    bool playerCerca;

    void Start()
    {
        if (EPulseText != null) EPulseText.SetActive(false);
    }

    void Update()
    {
        if (PauseMenu.isPaused) return;

        if (playerCerca && EPulseText != null)
            EPulseText.SetActive(!VD.isActive);

        if (playerCerca && !VD.isActive && Input.GetKeyDown(KeyCode.E))
            manager.StartDialogue(GetComponent<VIDE_Assign>());
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerCerca = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerCerca = false;
            if (EPulseText != null) EPulseText.SetActive(false);
        }
    }
}