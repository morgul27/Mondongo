using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VIDE_Data;

public class DialogueManager : MonoBehaviour
{
    [SerializeField] GameObject panel;
    [SerializeField] TMP_Text npcText;
    [SerializeField] Transform choicesContainer;
    [SerializeField] Button choiceButtonPrefab;

    [Header("Retratos")]
    [SerializeField] Image npcImage;
    [SerializeField] Image playerImage;

    List<GameObject> botones = new List<GameObject>();

    void Start()
    {
        panel.SetActive(false);
    }

    public void StartDialogue(VIDE_Assign dialogue)
    {
        VD.OnNodeChange += UpdateUI;
        VD.OnEnd += EndDialogue;

        // Por si tu juego bloquea el ratón
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        VD.BeginDialogue(dialogue);
        panel.SetActive(true);
    }

    void Update()
    {
        if (!VD.isActive) return;

        VD.NodeData data = VD.nodeData;

        if (data.isPlayer)
        {
            // También se puede elegir con teclas 1, 2, 3...
            for (int i = 0; i < data.comments.Length && i < 9; i++)
            {
                if (Input.GetKeyDown(KeyCode.Alpha1 + i))
                    SelectChoice(i);
            }
        }
        else if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            VD.Next();
        }
    }

    void UpdateUI(VD.NodeData data)
    {
        ClearChoices();

        if (data.isPlayer)
        {
            if (data.sprite != null) playerImage.sprite = data.sprite;
            playerImage.gameObject.SetActive(true);
            npcImage.gameObject.SetActive(false);

            npcText.text = "";

            for (int i = 0; i < data.comments.Length; i++)
            {
                Button b = Instantiate(choiceButtonPrefab, choicesContainer);
                b.GetComponentInChildren<TMP_Text>().text = (i + 1) + ". " + data.comments[i];
                // Con corchetes
                //(i + 1) + ") " + data.comments[i]
                //// Con número en negrita y color (TMP admite rich text)
                //"<b><color=#FFD700>" + (i + 1) + ".</color></b> " + data.comments[i]

                //// Icono de la opción
                //Image icon = b.transform.Find("Icon").GetComponent<Image>();
                //Sprite s = (data.sprites != null && i < data.sprites.Length) ? data.sprites[i] : null;
                //icon.gameObject.SetActive(s != null);
                //if (s != null) icon.sprite = s;

                int index = i;
                b.onClick.AddListener(() => SelectChoice(index));

                botones.Add(b.gameObject);
            }
        }
        else
        {
            if (data.sprite != null) npcImage.sprite = data.sprite;
            npcImage.gameObject.SetActive(true);
            playerImage.gameObject.SetActive(false);

            npcText.text = data.comments[data.commentIndex];
        }
    }

    void SelectChoice(int index)
    {
        VD.nodeData.commentIndex = index;
        VD.Next();
    }

    void ClearChoices()
    {
        foreach (GameObject b in botones) Destroy(b);
        botones.Clear();
    }

    void EndDialogue(VD.NodeData data)
    {
        VD.OnNodeChange -= UpdateUI;
        VD.OnEnd -= EndDialogue;
        VD.EndDialogue();
        ClearChoices();
        panel.SetActive(false);
    }

    void OnDisable()
    {
        VD.OnNodeChange -= UpdateUI;
        VD.OnEnd -= EndDialogue;
        if (VD.isActive) VD.EndDialogue();
    }
}