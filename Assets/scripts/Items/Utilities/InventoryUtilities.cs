using System.Collections.Generic;
using UnityEngine;

namespace SteamAndWand.Items
{
     /// <summary>
    /// Helper methods for moving items between inventories.
    /// </summary>
    public static class InventoryUtilities
    {
        public static bool TransferItem(
            Inventory source,
            Inventory destination,
            ItemDefinition item,
            int quantity = 1)
        {
            if(source == null || destination == null || item == null || quantity <=0 )
            {
                return false;
            }
            if(!source.HasItem(item, quantity))
            {
                return false;
            }
            if(!destination.AddItem(item, quantity))
            {
                return false;
            }
            if(!source.RemoveItem(item, quantity))
            {
                destination.RemoveItem(item, quantity);
                return false;
            }

            

            return true;
        }
        /// <summary>
        /// Transfers all item stacks from one inventory to another.
        /// </summary>
        public static int TransferAllItems(
    Inventory source,
    Inventory destination)
{
    if(source == null || destination == null)
            {
                return 0;
            }
    List<InventoryItem> itemsToTransfer =
        new List<InventoryItem>(source.Items);

        int transfeeredCount = 0;

    foreach (InventoryItem inventoryItem in itemsToTransfer)
    {
        if(inventoryItem == null || inventoryItem.Item == null)
                {
                    continue;
                }
       bool transferred =  TransferItem(
            source,
            destination,
            inventoryItem.Item,
            inventoryItem.Quantity);

            if(transferred)
                {
                    transfeeredCount++;
                }
    }
    return transfeeredCount;
}
    }  
}


