using System.Collections.Generic;
using UnityEngine;
using System;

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
        public bool StartQuest(QuestDefinition quest)
        {
            if (!IsQuestValid(quest))
            {
                return false;
            }

            QuestState currentState = GetQuestState(quest);

            if (currentState != QuestState.Inactive)
            {
                Debug.Log(
                    $"Quest '{quest.QuestName}' cannot start because it is {currentState}.");

                return false;
            }

            questStates[quest.QuestId] = QuestState.Active;
            NotifyQuestStateChanged();

            Debug.Log(
                $"Quest started: {quest.QuestName}\n" +
                $"Objective: {quest.ObjectiveText}");

            return true;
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
    }
}