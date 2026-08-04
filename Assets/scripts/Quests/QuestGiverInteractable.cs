using UnityEngine;
using SteamAndWand.Dialogue;
using SteamAndWand.Interaction;
using SteamAndWand.Quests;
using System.Data.Common;
using Unity.VisualScripting;

namespace SteamAndWand.Quests
{
    /// <summary>
    /// Starts an assigned quest and displays an NPC conversation.
    /// </summary>
    public class QuestGiverInteractable : BaseInteractable
    {
        [Header("Dialogue")]
        [SerializeField] private DialogueController dialogueController;

        [SerializeField]
        private DialogueConversation beforeQuestConversation;

        [SerializeField]
        private DialogueConversation activeQuestConversation;

        [SerializeField]
        private DialogueConversation completedQuestConversation;

        [Header("Quests")]
        [SerializeField] private QuestManager questManager;

        [SerializeField] private QuestDefinition quest;


        public override void Interact(GameObject interactingObject)
{
    DialogueConversation conversationToPlay = beforeQuestConversation;

    if (questManager != null && quest != null)
    {
        QuestState state = questManager.GetQuestState(quest);

        switch (state)
        {
            case QuestState.Inactive:

                questManager.StartQuest(quest);
                conversationToPlay = beforeQuestConversation;
                break;

            case QuestState.Active:

                conversationToPlay = activeQuestConversation;
                break;

            case QuestState.Completed:

                conversationToPlay = completedQuestConversation;
                break;
        }
    }

    if (dialogueController != null &&
        conversationToPlay != null)
    {
        dialogueController.StartDialogue(conversationToPlay);
    }
}
}
}



