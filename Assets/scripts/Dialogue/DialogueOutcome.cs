using UnityEngine;
using SteamAndWand.Quests;
using System;


namespace SteamAndWand.Dialogue
{   /// <summary>
    /// A gameplay result applied when a dialogue choice is selected.
    /// </summary>
    [Serializable]
    public class DialogueOutcome 
    {
         [SerializeField] 
         private DialogueOutcomeType outcomeType;

          [SerializeField]
          private QuestDefinition quest;

           [SerializeField]
           [Min(0)]
           private int questStageIndex;

        /// <summary>
        /// Applies this dialogue outcome.
        /// </summary>
        public void Apply(QuestManager questManager)
        {
            if(questManager == null)
            {
                Debug.LogWarning(
                    "Dialogue outcome could not be applied because no QuestManager was provided.");

                return;
            }

            if(quest == null)
            {
                 Debug.LogWarning(
                    "Dialogue outcome could not be applied because no quest was assigned.");

                return;
            }

            switch(outcomeType)
            {
                case DialogueOutcomeType.StartQuest:
                questManager.StartQuest(quest);
                break;

                case DialogueOutcomeType.SetQuestStage:
                questManager.AdvanceQuestStage(quest);
                break;

                case DialogueOutcomeType.AdvanceQuestStage:
                questManager.AdvanceQuestStage(quest);
                break; 

                case DialogueOutcomeType.CompleteQuest:
                questManager.CompleteQuest(quest);
                break;


            }
        }
    }

}

