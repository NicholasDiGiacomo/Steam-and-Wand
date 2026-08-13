using System;
using UnityEngine;
using SteamAndWand.Items;

namespace SteamAndWand.Quests
{
    /// <summary>
    /// Defines one step in a quest.
    /// </summary>
    [Serializable]
    public class QuestStageDefinition
    {
        [SerializeField]
        private string stageName;

        [SerializeField]
        [TextArea(2, 5)]
        private string objectiveText;

        [Header("Optional Inventory Requirement")]
        [SerializeField]
        private ItemDefinition requiredItem;

        [SerializeField]
        [Min(1)]
        private int requiredQuantity = 1;

        /// <summary>
        /// Gets the display name of this quest stage.
        /// </summary>
        public string StageName => stageName;

        /// <summary>
        /// Gets the objective text shown to the player.
        /// </summary>
        public string ObjectiveText => objectiveText;

        /// <summary>
        /// Gets the item required to complete this stage through inventory progress.
        /// </summary>
        public ItemDefinition RequiredItem => requiredItem;

        /// <summary>
        /// Gets the required quantity of the item.
        /// </summary>
        public int RequiredQuantity => requiredQuantity;

        /// <summary>
        /// Gets whether this stage has an inventory-based completion requirement.
        /// </summary>
        public bool HasInventoryRequirement => requiredItem != null;
    }
}