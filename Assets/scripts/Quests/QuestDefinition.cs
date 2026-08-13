using UnityEngine;
using System.Collections.Generic;
using SteamAndWand.Items;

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

        [Header("Stages")]
        [SerializeField] 
        private List<QuestStageDefinition> stages = new List<QuestStageDefinition>();

        [Header("Optional Inventory Requirement")]
        [SerializeField]
        private ItemDefinition requiredItem;

        [SerializeField]
        [Min(1)]
        private int requiredQuantity = 1;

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

        /// <summary>
        /// Gets all stages belonging to this quest.
        /// </summary>
        public IReadOnlyList<QuestStageDefinition> Stages => stages;
        /// <summary>
        /// Gets the number of stages in this quest.
        /// </summary>
        public int StageCount => stages.Count;

         public ItemDefinition RequiredItem => requiredItem;

        public int RequiredQuantity => requiredQuantity;

        public bool HasInventoryRequirement => requiredItem != null;

        /// <summary>
        /// Gets a stage by index.
        /// </summary>
        public QuestStageDefinition GetStage(int index)
        {
            if(index < 0 || index >= stages.Count)
            {
                return null;
            }
            return stages[index];
        }
        
    }
}



