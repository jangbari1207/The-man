using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

using System;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    public GameObject dialoguePanel;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI dialogueText;

    public Action OnEndDialog;

    private Queue<string> sentences;

    void Awake()
    {
        Instance = this;
        sentences = new Queue<string>();
    }

    void Update()
    {
        if (dialoguePanel.activeSelf && Input.GetKeyDown(KeyCode.Space))
        {
            DisplayNextSentence();
        }
    }

    public void StartDialogue(string npcName, string[] lines)
    {
        dialoguePanel.SetActive(true);
        nameText.text = npcName;

        sentences.Clear();
        foreach (string line in lines)
        {
            sentences.Enqueue(line);
        }

        DisplayNextSentence();
    }

    public void DisplayNextSentence()
    {
        if (sentences.Count == 0)
        {
            EndDialogue();
            return;
        }

        string sentence = sentences.Dequeue();
        StopAllCoroutines();
        StartCoroutine(TypeSentence(sentence));
    }

    IEnumerator TypeSentence(string sentence)
    {
        
        dialogueText.text = "";
        foreach (char letter in sentence.ToCharArray())
        {
            dialogueText.text += letter;
            
            if (SoundManager.Instance != null && letter != ' ')
            {
                
                SoundManager.Instance.PlaySfx(SoundManager.SfxType.Text);
            }
            yield return new WaitForSeconds(0.02f);
        }
    }

    void EndDialogue()
    {
        OnEndDialog?.Invoke();
        dialoguePanel.SetActive(false);
    }
}