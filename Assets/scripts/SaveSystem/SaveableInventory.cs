using UnityEngine;
using SteamAndWand.Items;

namespace SteamAndWand.SaveSystem
{
    /// <summary>
    /// Makes an Inventory identifiable and restorable by the save system.
    /// </summary>
    [RequireComponent(typeof(Inventory))]
    public class SaveableInventory : MonoBehaviour
    {
        [SerializeField]
        private string inventoryId;

        [SerializeField]
        private Inventory inventory;

        public string InventoryId => inventoryId;

        private void Awake()
        {
            if (inventory == null)
            {
                inventory = GetComponent<Inventory>();
            }
        }

        /// <summary>
        /// Captures this inventory's contents for saving.
        /// </summary>
       public InventorySaveData CaptureData()
        {
            InventorySaveData saveData =
                new InventorySaveData
                {
                    inventoryId = inventoryId
                };

            if (inventory == null)
            {
                return saveData;
            }

            foreach (InventoryItem inventoryItem in inventory.Items)
            {
                if (inventoryItem == null ||
                    inventoryItem.Item == null)
                {
                    continue;
                }

                if (string.IsNullOrWhiteSpace(inventoryItem.Item.ItemId))
{
    Debug.LogWarning(
        $"{inventoryItem.Item.DisplayName} has no ItemId and cannot be saved.");

    continue;
}

if (string.IsNullOrWhiteSpace(inventoryItem.Item.ItemId))
{
    Debug.LogWarning(
        $"{inventoryItem.Item.DisplayName} has no ItemId and cannot be saved.");

    continue;
}

    saveData.items.Add(
        new InventoryItemSaveData
        {
             itemId = inventoryItem.Item.ItemId,
            quantity = inventoryItem.Quantity
        });
            }

            return saveData;
        }

        /// <summary>
        /// Restores this inventory's contents from saved data.
        /// </summary>
         public void RestoreData(
            InventorySaveData saveData,
            ItemDatabase itemDatabase)
        {
            if (inventory == null ||
                saveData == null ||
                itemDatabase == null)
            {
                return;
            }

            inventory.Clear();

            foreach (InventoryItemSaveData savedItem in saveData.items)
            {
                if (savedItem == null ||
                    string.IsNullOrWhiteSpace(savedItem.itemId) ||
                    savedItem.quantity <= 0)
                {
                    continue;
                }

                ItemDefinition item =
                    itemDatabase.GetItemById(savedItem.itemId);

                if (item == null)
                {
                    Debug.LogWarning(
                        $"Could not restore unknown item ID: {savedItem.itemId}");

                    continue;
                }

                inventory.AddItem(
                    item,
                    savedItem.quantity);
            }
        }

        /// <summary>
        /// Checks whether this inventory has a valid save ID.
        /// </summary>
        public bool HasValidInventoryId()
        {
            return !string.IsNullOrWhiteSpace(inventoryId);
        }
        private void OnValidate()
        {
            if(string.IsNullOrWhiteSpace(inventoryId))
            {
                Debug.LogWarning(
                    $"{name} has a savable inventory with no InventoryId.",
                    this);
            }
        }
    }
}