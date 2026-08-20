using System;
using System.IO;
using UnityEngine;

namespace SteamAndWand.SaveSystem
{
    /// <summary>
    /// Handles saving and loading game data.
    /// This first version only proves file write/read works.
    /// </summary>
    public class SaveLoadManager : MonoBehaviour
    {
        private const string SaveFileName = "savegame.json";

        private string SaveFilePath =>
            Path.Combine(Application.persistentDataPath, SaveFileName);

        /// <summary>
        /// Saves the current game.
        /// </summary>
        public void SaveGame()
        {
            SaveGameData saveData =
                new SaveGameData
                {
                    savedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    note = "Steam and Wand save test"
                };

            string json =
                JsonUtility.ToJson(saveData, true);

            File.WriteAllText(SaveFilePath, json);

            Debug.Log($"Game saved to: {SaveFilePath}");
        }

        /// <summary>
        /// Loads the current game.
        /// </summary>
        public void LoadGame()
        {
            if (!File.Exists(SaveFilePath))
            {
                Debug.LogWarning("No save file found.");
                return;
            }

            string json =
                File.ReadAllText(SaveFilePath);

            SaveGameData saveData =
                JsonUtility.FromJson<SaveGameData>(json);

            Debug.Log(
                $"Loaded save from {saveData.savedAt}: {saveData.note}");
        }
    }

    [Serializable]
    public class SaveGameData
    {
        public string savedAt;
        public string note;
    }
}