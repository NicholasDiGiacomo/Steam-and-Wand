using UnityEngine;
using SteamAndWand.Dialogue;
using SteamAndWand.Interaction;
using SteamAndWand.World;

namespace SteamAndWand.Quests
{
    /// <summary>
    /// Starts an assigned quest and displays an NPC conversation.
    /// </summary>
    public class QuestGiverInteractable : BaseInteractable
    {
        [Header("Dialogue")]
        [SerializeField]
        private DialogueController dialogueController;

        [SerializeField]
        private DialogueConversation beforeQuestConversation;

        [SerializeField]
        private DialogueConversation activeQuestConversation;

        [SerializeField]
        private DialogueConversation completedQuestConversation;

        [Header("Quests")]
        [SerializeField]
        private QuestManager questManager;

        [SerializeField]
        private QuestDefinition quest;

       

        [Header("Introduction")]
        [SerializeField]
        private WorldFlagManager worldFlagManager;

        [SerializeField]
        private string introductionFlagId = "npc.engineer.met";

        
        [Header("Quest Stage Conversations")]
        [SerializeField]
        private DialogueConversation instructionConversation;

        [SerializeField]
        private DialogueConversation repairReminderConversation;

        [SerializeField]
        private DialogueConversation turnInConversation;

        
/// <summary>
/// Opens dialogue appropriate to the Engineer's
/// relationship with the player and quest progress.
/// </summary>
public override void Interact(GameObject interactingObject)
{
    if (questManager == null || quest == null)
    {
        Debug.LogWarning(
            $"{name} is missing quest references.");
        return;
    }

    QuestState questState =
        questManager.GetQuestState(quest);

    // The quest has not been accepted.
    if (questState == QuestState.Inactive)
{
    if (dialogueController == null ||
        beforeQuestConversation == null ||
        worldFlagManager == null)
    {
        Debug.LogWarning(
            $"{name} is missing dialogue references.");
        return;
    }

    if (!worldFlagManager.HasFlag(introductionFlagId))
    {
        // First meeting: play the introduction.
        dialogueController.StartConversation(
            beforeQuestConversation, 0);

        worldFlagManager.SetFlag(introductionFlagId);
    }
    else
    {
        // Subsequent meetings: skip the introduction.
        dialogueController.StartConversation(
            beforeQuestConversation, 1);
    }

    return;
}

    // The quest has already been completed.
    if (questState == QuestState.Completed)
    {
        PlayConversation(completedQuestConversation);
        return;
    }

    //
        int stageIndex =
    questManager.GetCurrentStageIndex(quest);

Debug.Log(
    $"Engineer: Quest '{quest.QuestName}' is at stage {stageIndex}.");

    //

    // Select dialogue according to active quest stage.
    // int stageIndex =
    //     questManager.GetCurrentStageIndex(quest);

        

    switch (stageIndex)
    {
        case 0:
            PlayConversation(activeQuestConversation);
            break;

        case 1:
            PlayConversation(instructionConversation);
            break;

        case 2:
            PlayConversation(repairReminderConversation);
            break;

        case 3:
            PlayConversation(turnInConversation);
            break;

        default:
            Debug.LogWarning(
                $"No Engineer dialogue configured for stage {stageIndex}.");
            break;
    }
}

       

        private void PlayConversation(
    DialogueConversation conversation)
{
    if (dialogueController == null)
    {
        Debug.LogWarning(
            $"{name} has no DialogueController assigned.");
        return;
    }

    if (conversation == null)
    {
        Debug.LogWarning(
            $"{name} has no DialogueConversation assigned.");
        return;
    }

    Debug.Log(
        $"Engineer is opening conversation: {conversation.name}");

    dialogueController.StartConversation(conversation);
}
    }
}