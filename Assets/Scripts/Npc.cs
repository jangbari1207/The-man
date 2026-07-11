using UnityEngine;

public class Npc : MonoBehaviour
{
    public string npcName;
    [TextArea(3, 10)]
    public string[] dialogueLines;

    private bool hasTalked = false;
    private bool isDialogueFinishedPermanent = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (isDialogueFinishedPermanent) return;

        if (other.CompareTag("Player") && !hasTalked)
        {
            if (!DialogueManager.Instance.dialoguePanel.activeSelf)
            {
                DialogueManager.Instance.StartDialogue(npcName, dialogueLines);
                hasTalked = true;
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (hasTalked && !DialogueManager.Instance.dialoguePanel.activeSelf)
            {
                isDialogueFinishedPermanent = true;
                Destroy(gameObject);
            }
            hasTalked = false;
        }
    }
}