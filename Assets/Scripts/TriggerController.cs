using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class TriggerController : Interactable
{
    [SerializeField] string[] lines;
    [SerializeField] AudioClip[] voiceLines;
    [SerializeField] int[] speakersIndexes;
    public bool hasBeenInteractedWith = false, isOneTimeInteractable = false;
    public override void Interact()
    {
        Debug.Log("interacting");
        DialogueManager.instance.onDialogueEnd.RemoveAllListeners();
        DialogueManager.instance.EndDialogue();
        GameManager.instance.targetIsEscapingText.gameObject.SetActive(false);
        DialogueManager.instance.onDialogueEnd.AddListener(AfterDialogue);
        DialogueManager.instance.StartDialogue(lines, speakersIndexes, voiceLines);
    }

    void AfterDialogue()
    {
        hasBeenInteractedWith = true;
        DialogueManager.instance.onDialogueEnd.RemoveListener(AfterDialogue);

        if (interactionBlocksSavingGame)
        {
            GameManager.instance.canSaveGame = false;
        }
        else
        {
            GameManager.instance.canSaveGame = true;
        }
        if (interactionProgressesStory)
        { //dialogue end progresses story
            StoryManager.instance.ProgressStory();
        }
        if (interactionSavesGame)
        { //dialogue end saves game
            GameManager.instance.SaveGame();
        }
        if (isOneTimeInteractable)
        {
            gameObject.SetActive(false);
        }
    }
}
