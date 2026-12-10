using System;
using UnityEngine;

namespace SteamAndWand.Items
{
    [Serializable]
    public class ItemRequirement
    {
       [SerializeField] 
       private ItemDefinition requiredItem;

       [SerializeField]
       [Min(1)]
       private int requiredQuantity = 1;

         /// <summary>
        /// Gets the required item.
        /// </summary>
       public ItemDefinition RequiredItem => requiredItem;
        /// <summary>
        /// Gets the required quantity.
        /// </summary>
       public int RequiredQuantity => requiredQuantity;

       /// <summary>
        /// Checks whether the supplied inventory meets this requirement.
        /// </summary>
        public bool IsMetBy(Inventory inventory)
        {
            if(inventory == null || 
                requiredItem == null)
            {
                return false;
            }

            return inventory.HasItem(
                requiredItem,
                requiredQuantity);
        }

        /// <summary>
        /// Gets display text for this requirement.
        /// </summary>
        public string GetDisplayText()
        {
            if(requiredItem == null)
            {
                return "[Missing Item]";
            }

            if(requiredQuantity <= 1)
            {
                return $"[{requiredItem.DisplayName}]";
            }

            return $"[{requiredItem.DisplayName} x{requiredQuantity}]";
        }
    }
}

