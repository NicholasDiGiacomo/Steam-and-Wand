using System.Collections.Generic;
using UnityEngine;

namespace SteamAndWand.Items
{   /// <summary>
    /// Stores all item definitions that can be restored from save data.
    /// </summary>
    [CreateAssetMenu(
        fileName = "Item Database",
         menuName = "Steam And Wand/Items/ Item Database"
    )]
    public class ItemDatabase : ScriptableObject
{
    [SerializeField] 
    private ItemDefinition[] items;

        /// <summary>
        /// Finds an item definition by its unique item ID.
        /// </summary>
        public ItemDefinition GetItemById(string itemId)
        {
            if(string.IsNullOrWhiteSpace(itemId))
            {
                return null;
            }

            foreach (ItemDefinition item in items)
            {
                if(item == null)
                {
                    continue;
                }

                if(item.ItemId == itemId)
                {
                    return item;
                }
            }
            return null;
        }


        /// <summary>
        /// Checks the item database for missing or duplicate item IDs.
        /// </summary>
        public bool ValidateDatabase()
        {
            bool isValid = true;

            HashSet<string> seenItemIds =
                new HashSet<string>();

                foreach (ItemDefinition item in items)
                {
                    if(item == null)
                {
                    continue;
                }

                if(string.IsNullOrWhiteSpace(item.ItemId))
                {
                    Debug.LogWarning(
                        $"Item '{item.name}' has no itemId and cannot be saved correctly",
                        item);

                        isValid = false;
                        continue;
                }
                if(!seenItemIds.Add(item.ItemId))
                {
                    Debug.LogWarning( 
                        $"Duplicate ItemId found in ItemDatabase: '{item.ItemId}'.",
                        item);

                        isValid = false;
                }
            }
            return isValid;
        }

        private void OnValidate()
        {
            ValidateDatabase();
        }
}
}


