using System.Collections.Generic;
using UnityEngine;
using System;
using SteamAndWand.Items;

namespace SteamAndWand.Quests
{
    /// <summary>
    /// Tracks the runtime state of quests during gameplay.
    /// </summary>
    public class QuestManager : MonoBehaviour
    {
        [Header("Known Quests")]
        [SerializeField] private QuestDefinition[] knownQuests;
        private readonly Dictionary<string, QuestState> questStates =
            new Dictionary<string, QuestState>();

            private readonly Dictionary<string, int> questStageIndexes =
            new Dictionary<string, int>();

            /// <summary>
            /// Gets the quest definitions known to this manager.
            /// </summary>
        public IReadOnlyList<QuestDefinition> KnownQuests => knownQuests;

        /// <summary>
        /// Raised whenever a quest state changes.
        /// </summary>
        public event Action QuestStateChanged;

        /// <summary>
        /// Starts a quest if it is currently inactive.
        /// </summary>
        /// <param name="quest">The quest that should be started.</param>
        /// <returns>True if the quest was successfully started.</returns>
        public void StartQuest(QuestDefinition quest)
{
    if (quest == null)
    {
        return;
    }

    QuestState currentState =
        GetQuestState(quest);

    if (currentState != QuestState.Inactive)
    {
        return;
    }

    questStates[quest.QuestId] =
        QuestState.Active;

    questStageIndexes[quest.QuestId] = 0;

    NotifyQuestStateChanged();
}

        /// <summary>
        /// Completes a quest if it is currently active.
        /// </summary>
        /// <param name="quest">The quest that should be completed.</param>
        /// <returns>True if the quest was successfully completed.</returns>
        public bool CompleteQuest(QuestDefinition quest)
        {
            if (!IsQuestValid(quest))
            {
                return false;
            }

            if (GetQuestState(quest) != QuestState.Active)
            {
                Debug.Log(
                    $"Quest '{quest.QuestName}' cannot be completed because it is not active.");

                return false;
            }

            questStates[quest.QuestId] = QuestState.Completed;
            NotifyQuestStateChanged();

            Debug.Log($"Quest completed: {quest.QuestName}");

            return true;
        }

        /// <summary>
        /// Gets the current runtime state of a quest.
        /// </summary>
        public QuestState GetQuestState(QuestDefinition quest)
        {
            if (!IsQuestValid(quest))
            {
                return QuestState.Inactive;
            }

            if (questStates.TryGetValue(
                    quest.QuestId,
                    out QuestState state))
            {
                return state;
            }

            return QuestState.Inactive;
        }

        /// <summary>
        /// Determines whether a quest currently has the requested state.
        /// </summary>
        public bool HasState(
            QuestDefinition quest,
            QuestState requiredState)
        {
            return GetQuestState(quest) == requiredState;
        }

        private bool IsQuestValid(QuestDefinition quest)
        {
            if (quest == null)
            {
                Debug.LogWarning("A quest operation received no quest definition.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(quest.QuestId))
            {
                Debug.LogWarning(
                    $"Quest '{quest.name}' does not have a valid quest ID.");

                return false;
            }

            return true;
        }

        private void NotifyQuestStateChanged()
        {
            QuestStateChanged?.Invoke();
        }

        public int GetCurrentStageIndex(QuestDefinition quest)
        {
            if(quest == null)
            {
                return -1;
            }


            if(!questStageIndexes.TryGetValue(quest.QuestId, out int stageIndex))
            {
                return 0;
            }
            return stageIndex;
        }

        public QuestStageDefinition GetCurrentStage(QuestDefinition quest)
        {
            if(quest == null)
            {
               return null;
            }

            int stageIndex = GetCurrentStageIndex(quest);

            return quest.GetStage(stageIndex);
        }

        public bool AdvanceQuestStage(QuestDefinition quest)
        {
            if(quest == null)
            {
              return false;  
            }

            if(GetQuestState(quest) != QuestState.Active)
            {
                return false;
            }
             int currentStageIndex =
        GetCurrentStageIndex(quest);

            int nextStageIndex =  currentStageIndex + 1;

            if(nextStageIndex >= quest.StageCount)
            {
                CompleteQuest(quest);
            }

            if(nextStageIndex >= quest.StageCount)
            {
                CompleteQuest(quest);
                return true;
            }

            questStageIndexes[quest.QuestId] = nextStageIndex;

            NotifyQuestStateChanged();
            return true;
            
        }

public void CheckInventoryQuestProgress(Inventory inventory)
{
    Debug.Log("QuestManager is checking inventory quest progress.");

    if (inventory == null)
    {
        Debug.LogWarning("Inventory passed to QuestManager was null.");
        return;
    }

    foreach (QuestDefinition quest in knownQuests)
    {
        if (quest == null)
        {
            continue;
        }

        Debug.Log($"Checking quest: {quest.QuestName}");

        if (GetQuestState(quest) != QuestState.Active)
        {
            Debug.Log($"{quest.QuestName} is not active.");
            continue;
        }

        Debug.Log(
        $"{quest.QuestName} stage count: {quest.StageCount}");

        Debug.Log(
         $"{quest.QuestName} current stage index: {GetCurrentStageIndex(quest)}");

        QuestStageDefinition currentStage =
            GetCurrentStage(quest);

        if (currentStage == null)
        {
            Debug.LogWarning($"{quest.QuestName} has no current stage.");
            continue;
        }

        Debug.Log($"Current stage: {currentStage.StageName}");

        if (!currentStage.HasInventoryRequirement)
        {
            Debug.Log("Current stage has no inventory requirement.");
            continue;
        }

        Debug.Log(
            $"Stage requires {currentStage.RequiredItem.DisplayName} x{currentStage.RequiredQuantity}");

        int playerQuantity =
            inventory.GetQuantity(currentStage.RequiredItem);

        Debug.Log(
            $"Player has {playerQuantity} x {currentStage.RequiredItem.DisplayName}");

        if (inventory.HasItem(
                currentStage.RequiredItem,
                currentStage.RequiredQuantity))
        {
            Debug.Log("Inventory requirement met. Advancing quest stage.");
            AdvanceQuestStage(quest);
        }
        
    }
}
    }
}