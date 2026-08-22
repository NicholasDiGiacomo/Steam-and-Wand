using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using SteamAndWand.Quests;
using SteamAndWand.Items;

namespace SteamAndWand.SaveSystem
{
    /// <summary>
    /// Handles saving and loading game data.
    /// </summary>
    public class SaveLoadManager : MonoBehaviour
    {
        private const string SaveFileName = "savegame.json";

        [Header("Scene References")]
        [SerializeField]
        private Transform playerTransform;

        [SerializeField]
        private QuestManager questManager;

        [Header("Item Database")]
        [SerializeField]
        private ItemDatabase itemDatabase;

        private string SaveFilePath =>
            Path.Combine(
                Application.persistentDataPath,
                SaveFileName);

        /// <summary>
        /// Saves the current game state.
        /// </summary>
        public void SaveGame()
        {
            SaveGameData saveData =
                new SaveGameData
                {
                    savedAt = DateTime.Now.ToString(
                        "yyyy-MM-dd HH:mm:ss"),

                    player = CapturePlayerData(),

                    quests = questManager != null
                        ? questManager.CaptureQuestData()
                        : null,

                        inventories = CaptureInventoryData()
                };

            string json =
                JsonUtility.ToJson(saveData, true);

            File.WriteAllText(
                SaveFilePath,
                json);

            Debug.Log(
                $"Game saved to: {SaveFilePath}");
        }

        /// <summary>
        /// Loads the saved game state.
        /// </summary>
        public void LoadGame()
{
    if (!File.Exists(SaveFilePath))
    {
        Debug.LogWarning(
            "No save file found.");

        return;
    }

    string json =
        File.ReadAllText(SaveFilePath);

    SaveGameData saveData =
        JsonUtility.FromJson<SaveGameData>(json);

    if (saveData == null)
    {
        Debug.LogWarning(
            "Save file could not be loaded.");

        return;
    }

    RestorePlayerData(saveData.player);

    if (questManager != null)
    {
        questManager.RestoreQuestData(
            saveData.quests);
    }

    RestoreInventoryData(saveData.inventories);

    Debug.Log(
        $"Loaded save from {saveData.savedAt}");
}

        private PlayerSaveData CapturePlayerData()
        {
            if (playerTransform == null)
            {
                return null;
            }

            Vector3 position =
                playerTransform.position;

            return new PlayerSaveData
            {
                positionX = position.x,
                positionY = position.y,
                positionZ = position.z
            };
        }

        private void RestorePlayerData(
            PlayerSaveData playerData)
        {
            if (playerTransform == null ||
                playerData == null)
            {
                return;
            }

            Vector3 savedPosition =
                new Vector3(
                    playerData.positionX,
                    playerData.positionY,
                    playerData.positionZ);

            NavMeshAgent agent =
                playerTransform.GetComponent<NavMeshAgent>();

            if (agent != null && agent.enabled)
            {
                agent.Warp(savedPosition);
            }
            else
            {
                playerTransform.position = savedPosition;
            }
        }
        private List<InventorySaveData> CaptureInventoryData()
{
    List<InventorySaveData> savedInventories =
        new List<InventorySaveData>();

    SaveableInventory[] saveableInventories =
        FindObjectsByType<SaveableInventory>(
            FindObjectsSortMode.None);

    foreach (SaveableInventory saveableInventory in saveableInventories)
    {
        if (saveableInventory == null ||
            string.IsNullOrWhiteSpace(saveableInventory.InventoryId))
        {
            continue;
        }

        savedInventories.Add(
            saveableInventory.CaptureData());
    }

    return savedInventories;
}

private void RestoreInventoryData(
    List<InventorySaveData> savedInventories)
        {
            if(savedInventories == null ||
                itemDatabase == null)
            {
                return;
            }

            SaveableInventory[] saveableInventories =
            FindObjectsByType<SaveableInventory>(
                FindObjectsSortMode.None);

                foreach (InventorySaveData savedInventory in savedInventories)
                {
                    if(savedInventory == null || 
                        string.IsNullOrWhiteSpace(savedInventory.inventoryId))
                {
                    continue;
                }

                SaveableInventory matchingInventory = 
                FindSaveableInventoryById(
                    saveableInventories,
                    savedInventory.inventoryId);
                    if (matchingInventory == null)
        {
            Debug.LogWarning(
                $"Save file contains unknown inventory ID: {savedInventory.inventoryId}");

            continue;
        }

        matchingInventory.RestoreData(
            savedInventory,
            itemDatabase);
    }
}

private SaveableInventory FindSaveableInventoryById(
    SaveableInventory[] saveableInventories,
    string inventoryId)
{
    foreach (SaveableInventory saveableInventory in saveableInventories)
    {
        if (saveableInventory == null)
        {
            continue;
        }

        if (saveableInventory.InventoryId == inventoryId)
        {
            return saveableInventory;
        }
    }

    return null;
}
                
                
        }
    }
