using UnityEngine;
using SteamAndWand.Interaction;
using SteamAndWand.Quests;

namespace SteamAndWand.World
{
    /// <summary>
    /// Completes an assigned quest when used while that quest is active.
    /// </summary>
    public class QuestObjectiveInteractable : BaseInteractable
    {
        [Header("Quest")]
        [SerializeField]
        private QuestManager questManager;

        [SerializeField]
        private QuestDefinition quest;

        [Header("Messages")]
        [SerializeField, TextArea]
        private string inactiveMessage =
            "There is no reason to inspect this yet.";

        [SerializeField, TextArea]
        private string completionMessage =
            "You inspect the damaged machinery.";

        [SerializeField, TextArea]
        private string completedMessage =
            "You have already inspected this machinery.";

        public override void Interact(GameObject interactingObject)
        {
            if (questManager == null || quest == null)
            {
                Debug.LogWarning(
                    $"{name} is missing its quest references.");

                return;
            }

            QuestState state =
                questManager.GetQuestState(quest);

            switch (state)
            {
                case QuestState.Inactive:
                    Debug.Log(inactiveMessage);
                    break;

                case QuestState.Active:
                    Debug.Log(completionMessage);
                    questManager.CompleteQuest(quest);
                    break;

                case QuestState.Completed:
                    Debug.Log(completedMessage);
                    break;
            }
        }
    }
}