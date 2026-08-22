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
}
}


