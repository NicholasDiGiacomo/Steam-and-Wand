using System;
using System.Collections.Generic;
using SteamAndWand.Quests;
using UnityEngine;

namespace SteamAndWand.SaveSystem
{
    /// <summary>
    /// Root object for saved game data.
    /// </summary>
    [Serializable]
    public class SaveGameData 
    {
        public string savedAt;

        public PlayerSaveData player;

        public List<QuestSaveData> quests = 
        new List<QuestSaveData>();

        public List<InventorySaveData> inventories =
        new List<InventorySaveData>();

        public List<string> worldFlags = new();
         
    }

    /// <summary>
    /// Saved player state.
    /// </summary>
    [Serializable]
    public class PlayerSaveData
    {
        public float positionX;
        public float positionY;
        public float positionZ;
    }

     /// <summary>
    /// Saved quest state and stage progress.
    /// </summary>
    [Serializable]
    public class QuestSaveData
    {
        public string questId;
        public QuestState state;
        public int stageIndex;
    }

     /// <summary>
    /// Saved inventory state.
    /// </summary>
    [Serializable]
public class InventorySaveData
{
    public string inventoryId;

    public List<InventoryItemSaveData> items =
        new List<InventoryItemSaveData>();
}
/// <summary>
    /// Saved item stack inside an inventory.
    /// </summary>
[Serializable]
public class InventoryItemSaveData
{
    public string itemId;

    public int quantity;
}

    
    
}

