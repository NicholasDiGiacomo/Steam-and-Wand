using UnityEngine;
using TMPro;
using SteamAndWand.Quests;

namespace SteamAndWand.UI
{
    /// <summary>
    /// Displays the currently active quest during gameplay.
    /// </summary>
    public class ActiveQuestHudUI : MonoBehaviour
    {
        [Header("Quest data")]
        [SerializeField] 
        private QuestManager questManager;

        [Header("Hud")]
        [SerializeField]
        private GameObject trackerRoot;

        [SerializeField]
        private TMP_Text questNameText;

        [SerializeField]
        private TMP_Text questObjectiveText;

        [Header("Display")]
        [SerializeField]
        private bool hideWhenNoActiveQuest = true;

        void OnEnable()
        {
            if(questManager != null)
            {
                questManager.QuestStateChanged += Refresh;
            }
            Refresh();
        }

        void OnDisable()
        {
            if(questManager != null)
            {
                questManager.QuestStateChanged -= Refresh;
            }
        }

         /// <summary>
        /// Refreshes the active quest display.
        /// </summary>
         public void Refresh()
        {
            if (questManager == null)
            {
                SetTrackerVisible(false);
                return;
            }

            QuestDefinition activeQuest =
                GetFirstActiveQuest();

            if (activeQuest == null)
            {
                ClearQuestDisplay();

                if (hideWhenNoActiveQuest)
                {
                    SetTrackerVisible(false);
                }

                return;
            }

             SetTrackerVisible(true);

             if(questNameText != null)
            {
               questNameText.text = activeQuest.QuestName; 
            }
            if(questObjectiveText != null)
            {
               QuestStageDefinition currentStage =
             questManager.GetCurrentStage(activeQuest);

                if (currentStage != null)
                {
                questObjectiveText.text =
                    currentStage.ObjectiveText;
                }
                else
                {
                questObjectiveText.text =
                activeQuest.ObjectiveText;
                }
            }
        }

        private QuestDefinition GetFirstActiveQuest()
        {
            foreach (QuestDefinition quest in questManager.KnownQuests)
            {
                if(quest == null)
                {
                    continue;
                }

                QuestState state = questManager.GetQuestState(quest);

                if(state == QuestState.Active)
                {
                    return quest;
                }
            }
            return null;
        }

        private void ClearQuestDisplay()
        {
            if(questNameText != null)
            {
                questNameText.text = string.Empty;
            }
            if(questObjectiveText!= null)
            {
                questObjectiveText.text = string.Empty;            }
        }

        private void  SetTrackerVisible(bool isVisable)
        {
            if(trackerRoot != null)
            {
                trackerRoot.SetActive(isVisable);
            }
        }



    }

}


   