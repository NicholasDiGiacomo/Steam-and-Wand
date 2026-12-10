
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

        /// <summary>
        /// Opens the repair conversation if the quest
        /// has reached the repair stage.
        /// </summary>
        public override void Interact(GameObject interactingObject)
        {
            if (questManager == null || quest == null ||
                dialogueController == null || repairConversation == null)
            {
                Debug.LogWarning(
                    $"{name} is missing pump dialogue references.");
                return;
            }

            if (questManager.GetQuestState(quest) != QuestState.Active)
            {
                Debug.Log("The pump is not currently a quest objective.");
                return;
            }

            

            QuestState currentState =
            questManager.GetQuestState(quest);

            int currentStage =
                questManager.GetCurrentStageIndex(quest);

            Debug.Log(
                $"Pump interaction: Quest State = {currentState}, " +
                $"Current Stage = {currentStage}, " +
                $"Required Repair Stage = {repairStageIndex}");
            if (currentStage != repairStageIndex)
            {
                Debug.Log("The player is not at the repair stage.");
                return;
            }

            dialogueController.StartConversation(repairConversation);
        }
    }
}
