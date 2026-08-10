using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using SteamAndWand.Items;

namespace SteamAndWand.UI
{
    /// <summary>
    /// Displays the player's inventory.
    /// </summary>
    public class InventoryUI : MonoBehaviour
    {
        [Header("Inventory")]
        [SerializeField]
        private Inventory inventory;

        [Header("List")]
        [SerializeField]
        private Transform itemContainer;

        [SerializeField]
        private Button itemButtonPrefab;

        [Header("Details")]
        [SerializeField]
        private TMP_Text itemNameText;

        [SerializeField]
        private TMP_Text descriptionText;

        [SerializeField]
        private TMP_Text quantityText;

        private readonly List<Button> createdButtons =
            new();

        private void OnEnable()
        {
            if (inventory != null)
            {
                inventory.InventoryChanged += Refresh;
            }

            Refresh();
        }

        private void OnDisable()
        {
            if (inventory != null)
            {
                inventory.InventoryChanged -= Refresh;
            }
        }

        public void Refresh()
        {
            ClearButtons();
            ClearDetails();

            if (inventory == null)
                return;

            foreach (InventoryItem item in inventory.Items)
            {
                CreateButton(item);
            }
        }

        private void CreateButton(InventoryItem inventoryItem)
        {
            Button button =
                Instantiate(
                    itemButtonPrefab,
                    itemContainer);

            TMP_Text text =
                button.GetComponentInChildren<TMP_Text>();

            text.text =
                $"{inventoryItem.Item.DisplayName} x{inventoryItem.Quantity}";

            button.onClick.AddListener(() =>
                SelectItem(inventoryItem));

            createdButtons.Add(button);
        }

        private void SelectItem(
            InventoryItem inventoryItem)
        {
            itemNameText.text =
                inventoryItem.Item.DisplayName;

            descriptionText.text =
                inventoryItem.Item.Description;

            quantityText.text =
                $"Quantity: {inventoryItem.Quantity}";
        }

        private void ClearButtons()
        {
            foreach (Button button in createdButtons)
            {
                Destroy(button.gameObject);
            }

            createdButtons.Clear();
        }

        private void ClearDetails()
        {
            itemNameText.text = "";
            descriptionText.text = "";
            quantityText.text = "";
        }
    }
}