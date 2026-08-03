using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using SteamAndWand.Quests;

namespace SteamAndWand.UI
{
    /// <summary>
    /// Displays known quests and their current runtime states.
    /// </summary>
    public class QuestJournalUI : MonoBehaviour
    {
        [Header("Quest Data")]
        [SerializeField]
        private QuestManager questManager;

        [Header("Quest List")]
        [SerializeField]
        private Transform questButtonContainer;

        [SerializeField]
        private Button questButtonPrefab;

        [Header("Quest Details")]
        [SerializeField]
        private TMP_Text questNameText;

        [SerializeField]
        private TMP_Text questStateText;

        [SerializeField]
        private TMP_Text questDescriptionText;

        [SerializeField]
        private TMP_Text questObjectiveText;

        [Header("Display")]
        [SerializeField]
        private bool showInactiveQuests;

        private readonly List<Button> createdButtons =
            new List<Button>();

        private QuestDefinition selectedQuest;

        private void OnEnable()
        {
            RefreshQuestList();
        }

        /// <summary>
        /// Rebuilds the visible list of quests.
        /// </summary>
        public void RefreshQuestList()
        {
            ClearQuestButtons();
            ClearQuestDetails();

            if (questManager == null)
            {
                Debug.LogWarning(
                    "QuestJournalUI does not have a QuestManager assigned.");

                return;
            }

            if (questButtonPrefab == null ||
                questButtonContainer == null)
            {
                Debug.LogWarning(
                    "QuestJournalUI is missing its quest button references.");

                return;
            }

            IReadOnlyList<QuestDefinition> quests =
                questManager.KnownQuests;

            if (quests == null)
            {
                return;
            }

            QuestDefinition firstVisibleQuest = null;

            foreach (QuestDefinition quest in quests)
            {
                if (quest == null)
                {
                    continue;
                }

                QuestState state =
                    questManager.GetQuestState(quest);

                if (!showInactiveQuests &&
                    state == QuestState.Inactive)
                {
                    continue;
                }

                CreateQuestButton(quest, state);

                if (firstVisibleQuest == null)
                {
                    firstVisibleQuest = quest;
                }
            }

            if (firstVisibleQuest != null)
            {
                SelectQuest(firstVisibleQuest);
            }
        }

        private void CreateQuestButton(
            QuestDefinition quest,
            QuestState state)
        {
            Button newButton = Instantiate(
                questButtonPrefab,
                questButtonContainer);

            TMP_Text buttonText =
                newButton.GetComponentInChildren<TMP_Text>();

            if (buttonText != null)
            {
                buttonText.text =
                    $"{quest.QuestName} [{GetStateLabel(state)}]";
            }

            newButton.onClick.AddListener(
                () => SelectQuest(quest));

            createdButtons.Add(newButton);
        }

        private void SelectQuest(QuestDefinition quest)
        {
            if (quest == null || questManager == null)
            {
                return;
            }

            selectedQuest = quest;

            QuestState state =
                questManager.GetQuestState(quest);

            if (questNameText != null)
            {
                questNameText.text = quest.QuestName;
            }

            if (questStateText != null)
            {
                questStateText.text =
                    $"Status: {GetStateLabel(state)}";
            }

            if (questDescriptionText != null)
            {
                questDescriptionText.text =
                    quest.Description;
            }

            if (questObjectiveText != null)
            {
                questObjectiveText.text =
                    $"Objective:\n{quest.ObjectiveText}";
            }
        }

        private string GetStateLabel(QuestState state)
        {
            switch (state)
            {
                case QuestState.Active:
                    return "Active";

                case QuestState.Completed:
                    return "Completed";

                default:
                    return "Inactive";
            }
        }

        private void ClearQuestButtons()
        {
            foreach (Button button in createdButtons)
            {
                if (button != null)
                {
                    Destroy(button.gameObject);
                }
            }

            createdButtons.Clear();
        }

        private void ClearQuestDetails()
        {
            selectedQuest = null;

            if (questNameText != null)
            {
                questNameText.text = "No Quest Selected";
            }

            if (questStateText != null)
            {
                questStateText.text = string.Empty;
            }

            if (questDescriptionText != null)
            {
                questDescriptionText.text = string.Empty;
            }

            if (questObjectiveText != null)
            {
                questObjectiveText.text = string.Empty;
            }
        }
    }
}