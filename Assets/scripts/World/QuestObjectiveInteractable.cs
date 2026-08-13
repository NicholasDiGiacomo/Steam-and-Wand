using UnityEngine;
using SteamAndWand.Interaction;
using SteamAndWand.Quests;
using SteamAndWand.Items;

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

       [Header("Item Requirement")]
       [SerializeField]
       private ItemDefinition requiredItem;

       [SerializeField][Min(1)] 
       private int requireQuantity = 1;

       [SerializeField]
       private bool consumeRequiredItem;

       [SerializeField]
       [TextArea(2, 4)]
       private string missingItemMessage = "you need a spicific item to do thay";
       

        public override void Interact(GameObject interactingObject)
        {
            if (questManager == null)
    {
        Debug.LogWarning("QuestObjectiveInteractable has no QuestManager assigned.");
        return;
    }

    if (quest == null)
    {
        Debug.LogWarning("QuestObjectiveInteractable has no Quest assigned.");
        return;
    }

    if (questManager.GetQuestState(quest) == QuestState.Completed)
    {
        Debug.Log("This objective is already complete.");
        return;
    }

    if (questManager.GetQuestState(quest) != QuestState.Active)
    {
        Debug.Log("You do not have a reason to do this yet.");
        return;
    }

    if (!MeetsItemRequirement(interactingObject))
    {
        return;
    }

    questManager.AdvanceQuestStage(quest);

    Debug.Log($"Completed objective for quest: {quest.QuestName}");
}
        

        private bool MeetsItemRequirement (GameObject interactingObject)
        {
            if(requiredItem == null)
            {
                return true;
            }

            Inventory inventory = interactingObject.GetComponent<Inventory>();

            if(inventory == null)
            {
                inventory = interactingObject.GetComponentInParent<Inventory>();
            }

            if(inventory == null)
            {
                Debug.LogWarning("Interactor has no inventory component");
            }

            if(!inventory.HasItem(requiredItem, requireQuantity))
            {
                Debug.Log(missingItemMessage);
                return false;
            }

            if(consumeRequiredItem)
            {
                inventory.RemoveItem(requiredItem, requireQuantity);
            }
            return true;
        }
    }
}