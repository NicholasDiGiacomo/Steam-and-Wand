using UnityEngine;

namespace SteamAndWand.Quests
{
     /// <summary>
    /// Defines the permanent data associated with a quest.
    /// </summary>
    [CreateAssetMenu(
        fileName = "New Quest",
        menuName = "Steam and wand/Quests/Quest Definition"
    )]
   public class QuestDefinition : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] private string questId;

        [SerializeField] private string questName;

        [Header("Description")]

        [SerializeField, TextArea(2, 5)] private string description;

        [SerializeField, TextArea(2, 5)] private string objectiveText;

        /// <summary>
        /// Gets the unique identifier used to track this quest.
        /// </summary>
        public string QuestId => questId;
        /// <summary>
        /// Gets the name displayed to the player.
        /// </summary>

        public string QuestName => questName;
        /// <summary>
        /// Gets the quest's general description.
        /// </summary>

        public string Description => description;
        /// <summary>
        /// Gets the currently described objective.
        /// </summary>

        public string ObjectiveText => objectiveText;
        
    }
}



