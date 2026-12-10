
using UnityEngine;
using SteamAndWand.Interaction;
using SteamAndWand.Dialogue;
using SteamAndWand.Quests;

namespace SteamAndWand.World
{
    /// <summary>
    /// Opens the pump repair dialogue when the associated
    /// quest is at the correct stage.
    /// </summary>
    public class PumpDialogueInteractable : BaseInteractable
    {
        [Header("Dialogue")]
        [SerializeField]
        private DialogueController dialogueController;

        [SerializeField]
        private DialogueConversation repairConversation;

        [Header("Quest Requirements")]
        [SerializeField]
        private QuestManager questManager;

        [SerializeField]
        private QuestDefinition quest;

        [SerializeField]
        [Min(0)]
        private int repairStageIndex = 2;

        [Header("Repaired State")]
        [SerializeField]
        private DialogueConversation repairedConversation;

        /// <summary>
        /// Opens the repair conversation if the quest
        /// has reached the repair stage.
        /// </summary>
       
public override void Interact(GameObject interactingObject)
{
    if (questManager == null ||
        quest == null ||
        dialogueController == null ||
        repairConversation == null)
    {
        Debug.LogWarning(
            $"{name} is missing pump dialogue references.");
        return;
    }

    QuestState questState =
        questManager.GetQuestState(quest);

    int currentStage =
        questManager.GetCurrentStageIndex(quest);

    // Has the pump already been repaired?
    bool isRepaired =
        questState == QuestState.Completed ||
        (questState == QuestState.Active &&
         currentStage > repairStageIndex);

    if (isRepaired)
    {
        if (repairedConversation != null)
        {
            dialogueController.StartConversation(
                repairedConversation);
        }

        return;
    }

    // The quest has not been started.
    if (questState != QuestState.Active)
    {
        Debug.Log(
            "The pump is not currently a quest objective.");
        return;
    }

    // The player has not reached the repair stage.
    if (currentStage != repairStageIndex)
    {
        Debug.Log(
            "The player is not at the repair stage.");
        return;
    }

    // The pump still needs repair.
    dialogueController.StartConversation(
        repairConversation);
}

    }
}
