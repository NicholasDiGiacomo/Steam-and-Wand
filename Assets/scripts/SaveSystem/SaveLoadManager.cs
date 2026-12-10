using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using SteamAndWand.Quests;
using SteamAndWand.Items;
using SteamAndWand.World;

namespace SteamAndWand.SaveSystem
{
    /// <summary>
    /// Handles saving and loading game data.
    /// </summary>
    public class SaveLoadManager : MonoBehaviour
    {
        private const string SaveFilePrefix = "save_slot_";
        private const string SaveFileExtension = ".json";

        [Header("Save Slots")]
        [SerializeField]
        private int currentSlot = 1;

        [Header("Scene References")]
        [SerializeField]
        private Transform playerTransform;

        [SerializeField]
        private QuestManager questManager;

        [Header("Item Database")]
        [SerializeField]
        private ItemDatabase itemDatabase;

        [Header("World State")]
        [SerializeField]
        private WorldFlagManager worldFlagManager;

        /// <summary>
        /// Saves the current game state to the currently selected slot.
        /// </summary>
        public void SaveGame()
        {
            if (!ValidateSaveSystem())
            {
                Debug.LogWarning(
                    "Save cancelled because the save system has validation errors.");

                return;

}           
            SaveGameData saveData =
                new SaveGameData
                {
                    savedAt = DateTime.Now.ToString(
                        "yyyy-MM-dd HH:mm:ss"),

                    player = CapturePlayerData(),

                    quests = questManager != null
                        ? questManager.CaptureQuestData()
                        : null,

                    inventories = CaptureInventoryData(),

                    worldFlags = worldFlagManager != null
                    ? worldFlagManager.CaptureFlags()
                    : new List<string>()
                };

            string json =
                JsonUtility.ToJson(saveData, true);

            string saveFilePath =
                GetSaveFilePath(currentSlot);

            File.WriteAllText(
                saveFilePath,
                json);

            Debug.Log(
                $"Game saved to slot {currentSlot}: {saveFilePath}");
        }

        /// <summary>
        /// Loads the saved game state from the currently selected slot.
        /// </summary>
        public void LoadGame()
        {

            if (!ValidateSaveSystem())
            {
                Debug.LogWarning(
                    "Load cancelled because the save system has validation errors.");

                return;
            }
            string saveFilePath =
                GetSaveFilePath(currentSlot);

            if (!File.Exists(saveFilePath))
            {
                Debug.LogWarning(
                    $"No save file found in slot {currentSlot}.");

                return;
            }

            string json =
                File.ReadAllText(saveFilePath);

            SaveGameData saveData =
                JsonUtility.FromJson<SaveGameData>(json);



            if (saveData == null)
            {
                Debug.LogWarning(
                    $"Save file in slot {currentSlot} could not be loaded.");

                return;
            }

            if (worldFlagManager != null)
            {
                worldFlagManager.RestoreFlags(saveData.worldFlags);
            }

            RestorePlayerData(saveData.player);

            if (questManager != null)
            {
                questManager.RestoreQuestData(
                    saveData.quests);
            }

            RestoreInventoryData(
                saveData.inventories);

            Debug.Log(
                $"Loaded save from slot {currentSlot}. Saved at: {saveData.savedAt}");
        }

        /// <summary>
        /// Saves the current game state to the requested slot.
        /// </summary>
        public void SaveGameToSlot(int slot)
        {
            currentSlot =
                Mathf.Max(1, slot);

            SaveGame();
        }

        /// <summary>
        /// Loads the game state from the requested slot.
        /// </summary>
        public void LoadGameFromSlot(int slot)
        {
            currentSlot =
                Mathf.Max(1, slot);

            LoadGame();
        }

        /// <summary>
        /// Saves the game to slot 1.
        /// </summary>
        public void SaveSlot1()
        {
            SaveGameToSlot(1);
        }

        /// <summary>
        /// Saves the game to slot 2.
        /// </summary>
        public void SaveSlot2()
        {
            SaveGameToSlot(2);
        }

        /// <summary>
        /// Saves the game to slot 3.
        /// </summary>
        public void SaveSlot3()
        {
            SaveGameToSlot(3);
        }

        /// <summary>
        /// Loads the game from slot 1.
        /// </summary>
        public void LoadSlot1()
        {
            LoadGameFromSlot(1);
        }

        /// <summary>
        /// Loads the game from slot 2.
        /// </summary>
        public void LoadSlot2()
        {
            LoadGameFromSlot(2);
        }

        /// <summary>
        /// Loads the game from slot 3.
        /// </summary>
        public void LoadSlot3()
        {
            LoadGameFromSlot(3);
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
                playerTransform.position =
                    savedPosition;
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
            if (savedInventories == null ||
                itemDatabase == null)
            {
                return;
            }

            SaveableInventory[] saveableInventories =
                FindObjectsByType<SaveableInventory>(
                    FindObjectsSortMode.None);

            foreach (InventorySaveData savedInventory in savedInventories)
            {
                if (savedInventory == null ||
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

        private string GetSaveFilePath(
            int slot)
        {
            int safeSlot =
                Mathf.Max(1, slot);

            string fileName =
                $"{SaveFilePrefix}{safeSlot}{SaveFileExtension}";

            return Path.Combine(
                Application.persistentDataPath,
                fileName);
        }

        /// <summary>
/// Checks whether save-related scene references and IDs are valid.
/// </summary>
private bool ValidateSaveSystem()
        {
            bool isValid = true;

            if(playerTransform == null)
            {
                Debug.LogWarning(
            "SaveLoadManager has no playerTransform assigned.",
            this);

            isValid = false;
            }

            if(questManager == null)
            {
                Debug.LogWarning(
            "SaveLoadManager has no QuestManager assigned.",
            this);
            }
            if(itemDatabase == null)
            {
                Debug.LogWarning(
            "SaveLoadManager has no ItemDatabase assigned.",
            this);

            isValid = false;
            }
            else if(!itemDatabase.ValidateDatabase())
            {
                isValid = false;
            }

            SaveableInventory[] saveableInventories =
        FindObjectsByType<SaveableInventory>(
            FindObjectsSortMode.None);

            HashSet<string> seenInventoryIds =
            new HashSet<string>();

            foreach (SaveableInventory saveableInventory in saveableInventories)
            {
               if(saveableInventory == null)
                {
                    continue;
                }

                if(!saveableInventory.HasValidInventoryId())
                {
                    Debug.LogWarning(
                $"{saveableInventory.name} has a SaveableInventory with no InventoryId.",
                saveableInventory);

            isValid = false;
            continue;
                }

                if(!seenInventoryIds.Add(saveableInventory.InventoryId))
                {
                   Debug.LogWarning(
                $"Duplicate SaveableInventory ID found: '{saveableInventory.InventoryId}'. " +
                "Each saveable inventory must have a unique ID.",
                saveableInventory);

                 isValid = false;
                }


            }

            return isValid;
        }


        }
}