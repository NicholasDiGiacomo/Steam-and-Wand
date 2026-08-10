using System;
using UnityEngine;

namespace SteamAndWand.Items
{
    /// <summary>
    /// Represents one stack of items stored inside an inventory.
    /// </summary>
    [Serializable]
    public class InventoryItem
    {
        [SerializeField]
        private ItemDefinition item;

        [SerializeField]
        [Min(1)]
        private int quantity = 1;

        /// <summary>
        /// Gets the item definition represented by this inventory entry.
        /// </summary>
        public ItemDefinition Item => item;

        /// <summary>
        /// Gets or sets the number of items in this stack.
        /// </summary>
        public int Quantity
        {
            get => quantity;
            set => quantity = Mathf.Max(0, value);
        }

        /// <summary>
        /// Creates a new inventory entry.
        /// </summary>
        public InventoryItem(
            ItemDefinition item,
            int quantity)
        {
            this.item = item;
            this.quantity = Mathf.Max(1, quantity);
        }
    }
}