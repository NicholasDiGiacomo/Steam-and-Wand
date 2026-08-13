using UnityEngine;
using SteamAndWand.Items;

namespace SteamAndWand.Quests
{
    /// <summary>
    /// Watches an inventory and tells the quest manager when
    /// inventory-based quest progress may have changed.
    /// </summary>
    
    public class QuestInventoryWatcher : MonoBehaviour
    {
        [SerializeField]
        private Inventory inventory;

        [SerializeField]
        private QuestManager questManager;

       private void Awake()
        {
             if (inventory == null)
            {
            inventory = GetComponent<Inventory>();
            }

            if (inventory == null)
            {
            inventory = GetComponentInParent<Inventory>();
            }
        }

        void OnEnable()
        {
            if(inventory != null)
            {
                inventory.InventoryChanged += HandleInventoryChanged;
            }
        }

        void OnDisable()
        {
            if(inventory != null)
            {
                inventory.InventoryChanged -= HandleInventoryChanged;
            }
        }

        private void HandleInventoryChanged()
{
    Debug.Log("QuestInventoryWatcher detected inventory change.");

    if (questManager == null)
    {
        Debug.LogWarning("QuestInventoryWatcher has no QuestManager assigned.");
        return;
    }

    if (inventory == null)
    {
        Debug.LogWarning("QuestInventoryWatcher has no Inventory assigned.");
        return;
    }

    questManager.CheckInventoryQuestProgress(inventory);
}
    }

}