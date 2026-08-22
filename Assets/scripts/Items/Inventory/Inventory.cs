using UnityEngine;
using System;
using System.Collections.Generic;
using System.Data.Common;
using Unity.Mathematics;

namespace SteamAndWand.Items
{
    public class Inventory : MonoBehaviour
    {
        [SerializeField] private List<InventoryItem> items = new();

         /// <summary>
        /// Raised whenever the contents of the inventory change.
        /// </summary>
        public event Action InventoryChanged;


        /// <summary>
        /// Gets a read-only view of the inventory contents.
        /// </summary>
        public IReadOnlyList<InventoryItem> Items => items;

        public bool AddItem(
            ItemDefinition item, 
            int quantity = 1
        )
        {
            if(item == null || quantity <= 0)
            {
                return false;
            }

            if(item.Stackable)
            {
                InventoryItem existing = items.Find(i => i.Item == item);
                if(existing != null)
                {
                    existing.Quantity += quantity;

                    NotifyInventoryChanged();

                    return true;
                    
                }
            }

            items.Add( new InventoryItem(item, quantity));

          NotifyInventoryChanged();
            return true;
        }

        public bool RemoveItem(ItemDefinition item, int quantity = 1)
        {
            InventoryItem existing = FindItem(item);

            if(existing == null)
            {
                return false;
            }

            existing.Quantity -= quantity;

            if(existing.Quantity <= 0)
            {
                items.Remove(existing);
            }
            NotifyInventoryChanged();

            return true;
        }

        public void Clear()
        {
            items.Clear();
            NotifyInventoryChanged();
        }

        public bool HasItem(ItemDefinition item, int quantity = 1)
        {
            InventoryItem existing = FindItem(item);

            if(existing == null)
            {
                return false;
            }
            return existing.Quantity >= quantity;
        }

        public int GetQuantity(ItemDefinition item)
        {
            InventoryItem existing = FindItem(item);

            return existing?.Quantity ?? 0;
        }

        private InventoryItem FindItem(ItemDefinition item)
        {
            return items.Find(i => i.Item == item);
        }

        private void NotifyInventoryChanged()
        {
            InventoryChanged?.Invoke();
        }
    }
}


