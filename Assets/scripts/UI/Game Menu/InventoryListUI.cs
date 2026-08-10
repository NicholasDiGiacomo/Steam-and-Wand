using System;
using System.Collections.Generic;
using SteamAndWand.Items;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SteamAndWand.UI
{
     /// <summary>
    /// Displays the contents of one inventory as a clickable list.
    /// </summary>
    public class InventoryListUI : MonoBehaviour
    {
        [Header("List")]
        [SerializeField] private Transform itenContainer;

        [SerializeField] private Button itemButtonPrefab;

        [SerializeField] private TMP_Text emptyText;

        private readonly List<Button> createButtons = new List<Button>();

        private Inventory inventory;

        /// <summary>
        /// Raised when the player clicks an item in this inventory list.
        /// </summary>
        public event Action<ItemDefinition, int> ItemClicked;

        /// <summary>
        /// Displays a new inventory in this list.
        /// </summary>
        
        public void DesplayInventory(Inventory inventoryToDisplay)
        {
            if(inventory != null)
            {
                inventory.InventoryChanged -= Refresh;
            }

            inventory = inventoryToDisplay;

            if(inventory != null)
            {
                inventory.InventoryChanged += Refresh;
            }

            Refresh();
        }

        public void OnDisable()
        {
            if(inventory != null)
            {
                inventory.InventoryChanged -= Refresh;
                inventory = null;
            }
        }

        private void Refresh()
        {
            ClearButtons();

            if(inventory == null || inventory.Items.Count == 0)
            {
                SetEmptyTextVisable(true);
                return;
            }

            SetEmptyTextVisable(false);

            foreach (InventoryItem inventoryItem in inventory.Items)
            {
                if(inventory == null || inventory.Items.Count == 0)
                {
                    continue;
                }
                CreateButtons(inventoryItem);
            }

        }

        private void CreateButtons(InventoryItem inventoryItem)
        {
            Button button = Instantiate(itemButtonPrefab, itenContainer);

            TMP_Text buttonText = button.GetComponentInChildren<TMP_Text>();

            ItemDefinition item = inventoryItem.Item;
            int quantity = inventoryItem.Quantity;

            if(buttonText != null)
            {
                buttonText.text = $"{item.DisplayName} x{quantity}";
            }

            button.onClick.AddListener( () => ItemClicked?.Invoke(item, quantity));

            createButtons.Add(button);
        }

        private void ClearButtons()
        {
            foreach (Button button in createButtons)
            {
                if(button != null)
                {
                    Destroy(button.gameObject);
                }
            }
            createButtons.Clear();
        }

        private void SetEmptyTextVisable(bool isVisable)
        {
            if(emptyText != null)
            {
                emptyText.gameObject.SetActive(isVisable);
            }
        }
        
    }
}


