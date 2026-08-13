using UnityEngine;
using SteamAndWand.Dialogue;
using SteamAndWand.Interaction;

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

        [Header("Quest Turn In")]
        [SerializeField]
        private bool completeQuestWhenOnFinalStage = true;

        public override void Interact(GameObject interactingObject)
        {
            if (questManager == null || quest == null)
            {
                Debug.LogWarning($"{name} is missing quest references.");
                return;
            }

            QuestState questState =
                questManager.GetQuestState(quest);

            if (questState == QuestState.Inactive)
            {
                questManager.StartQuest(quest);

                PlayConversation(beforeQuestConversation);
                return;
            }

            if (questState == QuestState.Active)
            {
                if (IsQuestReadyToTurnIn())
                {
                    questManager.AdvanceQuestStage(quest);

                    PlayConversation(completedQuestConversation);
                    return;
                }

                PlayConversation(activeQuestConversation);
                return;
            }

            if (questState == QuestState.Completed)
            {
                PlayConversation(completedQuestConversation);
            }
        }

        private bool IsQuestReadyToTurnIn()
        {
            if (questManager == null || quest == null)
            {
                return false;
            }

            if (questManager.GetQuestState(quest) != QuestState.Active)
            {
                return false;
            }

            if (quest.StageCount <= 0)
            {
                return false;
            }

            int currentStageIndex =
                questManager.GetCurrentStageIndex(quest);

            int finalStageIndex =
                quest.StageCount - 1;

            return completeQuestWhenOnFinalStage &&
                   currentStageIndex == finalStageIndex;
        }

        private void PlayConversation(
            DialogueConversation conversation)
        {
            if (dialogueController == null)
            {
                Debug.LogWarning($"{name} has no DialogueController assigned.");
                return;
            }

            if (conversation == null)
            {
                Debug.LogWarning($"{name} has no DialogueConversation assigned.");
                return;
            }

            dialogueController.StartDialogue(conversation);
        }
    }
}