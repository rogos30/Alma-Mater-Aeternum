using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class NPCController : Interactable
{
    [SerializeField] int[] playables;
    [SerializeField] int[] enemies;
    [SerializeField] string[] preFightLines;
    [SerializeField] AudioClip[] preFightVoiceLines;
    [SerializeField] int[] preFightSpeakersIndexes;
    [SerializeField] string[] postFightLines;
    [SerializeField] AudioClip[] postFightVoiceLines;
    [SerializeField] int[] postFightSpeakersIndexes;
    [SerializeField] bool canRunFromFight;
    [SerializeField] int backgroundId;
    public bool hasBeenInteractedWith = false, isOneTimeInteractable = false;



    public override void Interact()
    {
        DialogueManager.instance.onDialogueEnd.RemoveAllListeners();
        DialogueManager.instance.onDialogueEnd.AddListener(AfterFirstDialogue);
        DialogueManager.instance.StartDialogue(preFightLines, preFightSpeakersIndexes, preFightVoiceLines);
    }

    void AfterFirstDialogue()
    {
        hasBeenInteractedWith = true;
        DialogueManager.instance.onDialogueEnd.RemoveListener(AfterFirstDialogue);
        BattleManager.instance.onBattleWon.RemoveAllListeners();

        if (playables.Length > 0)
        { //battle after dialogue
            BattleManager.instance.InitiateBattle(playables, enemies, backgroundId, false, canRunFromFight);
            BattleManager.instance.onBattleWon.AddListener(AfterBattle);
        }
        else
        {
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
    void AfterBattle()
    {
        BattleManager.instance.onBattleWon.RemoveListener(AfterBattle);
        if (postFightSpeakersIndexes.Length > 0)
        { //dialogue after battle
            DialogueManager.instance.StartDialogue(postFightLines, postFightSpeakersIndexes, postFightVoiceLines);

            if (interactionBlocksSavingGame)
            {
                DialogueManager.instance.onDialogueEnd.AddListener(() => GameManager.instance.canSaveGame = false);
            }
            else
            {
                DialogueManager.instance.onDialogueEnd.AddListener(() => GameManager.instance.canSaveGame = true);
            }
            if (interactionProgressesStory)
            {
                DialogueManager.instance.onDialogueEnd.AddListener(() => StoryManager.instance.ProgressStory()); //after dialogue progress story
            }
            if (interactionSavesGame)
            {
                DialogueManager.instance.onDialogueEnd.AddListener(GameManager.instance.SaveGame); //after dialogue save game
            }
            if (isOneTimeInteractable)
            {
                DialogueManager.instance.onDialogueEnd.AddListener(() => gameObject.SetActive(false));
            }
        }
        else
        {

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
            {
                GameManager.instance.SaveGame();
            }
            if (isOneTimeInteractable)
            {
                gameObject.SetActive(false);
            }
        }
    }
}
