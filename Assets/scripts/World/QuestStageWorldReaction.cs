using UnityEngine;
using SteamAndWand.Quests;

namespace SteamAndWand.World
{
    /// <summary>
    /// Updates world visuals according to the progress
    /// of an associated quest.
    /// </summary>
    
    [DisallowMultipleComponent]
    public class QuestStageWorldReaction : MonoBehaviour
{
    [Header("Quest Refrebces")]
    [SerializeField] 
    private QuestManager questManager;

    [SerializeField]
   private QuestDefinition quest;

    [Header("State Requirements")]
    [SerializeField] 
    [Min(0)]
    private int resolvedStageIndex = 3;

    [Header("Visual States")]
    [SerializeField]
    private GameObject unresolvedVisuals;
    [SerializeField]
    private GameObject resolvedVisuals;

    /// <summary>
    /// Gets whether the quest has reached
    /// the stage that resolves this world state.
    /// </summary>
    
    private bool IsResolved
        {
            get
            {
                if (questManager == null || quest == null)
                {
                    return false;
                }
            QuestState state =
                questManager.GetQuestState(quest);

            if (state == QuestState.Completed)
                {
                    return true;
                }

            return state == QuestState.Active &&
                    questManager.GetCurrentStageIndex(quest)
                    >= resolvedStageIndex;
            }
        }

        void OnEnable()
        {
            if (questManager != null)
            {
                questManager.QuestStateChanged += RefreshState;

            }

            RefreshState();
        }

        void OnDisable()
        {
            if (questManager != null)
            {
                questManager.QuestStateChanged -= RefreshState;
            }
        }

         /// <summary>
        /// Updates the visual appearance to reflect
        /// the current quest progress.
        /// </summary>
        
        public void RefreshState()
        {
            bool isResolved = IsResolved;

            if (unresolvedVisuals != null &&
                unresolvedVisuals != gameObject)
            {
                unresolvedVisuals.SetActive(!isResolved);
            }

            if (resolvedVisuals != null &&
                resolvedVisuals != gameObject)
            {
                resolvedVisuals.SetActive(isResolved);
            }
        }

    }
}


