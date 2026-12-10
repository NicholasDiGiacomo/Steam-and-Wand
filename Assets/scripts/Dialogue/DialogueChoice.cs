using System;
using System.Collections.Generic;
using UnityEngine;
using SteamAndWand.Characters;
using SteamAndWand.Items;
using SteamAndWand.Quests;

namespace SteamAndWand.Dialogue
{
    /// <summary>
    /// A player-selectable dialogue response.
    /// </summary>
    [Serializable]
    public class DialogueChoice
    {
        [SerializeField]
        private string choiceText;

        [SerializeField]
        private int nextNodeIndex = -1;

        [SerializeField]
        private bool endsConversation;

        [Header("Optional Requirements")]
        [SerializeField]
        private bool hideIfRequirementsNotMet;

        [SerializeField]
        private List<StatRequirement> statRequirements =
            new List<StatRequirement>();

        [SerializeField]
        private List<ItemRequirement> itemRequirements =
            new List<ItemRequirement>();

            [SerializeField]
            private List<DialogueOutcome> outcomes =
            new List<DialogueOutcome>();

        /// <summary>
        /// Gets the text shown on the choice button.
        /// </summary>
        public string ChoiceText => choiceText;

        /// <summary>
        /// Gets the index of the node this choice should jump to.
        /// </summary>
        public int NextNodeIndex => nextNodeIndex;

        /// <summary>
        /// Gets whether this choice immediately ends the conversation.
        /// </summary>
        public bool EndsConversation => endsConversation;

        /// <summary>
        /// Gets whether this choice should be hidden if requirements are not met.
        /// </summary>
        public bool HideIfRequirementsNotMet => hideIfRequirementsNotMet;

        /// <summary>
        /// Checks whether this choice's requirements are met.
        /// </summary>
        public bool AreRequirementsMet(
            CharacterStats characterStats,
                Inventory inventory)
        {
           if(!AreStatRequirementsMet(characterStats))
            {
                return false;
            }

           if (!AreItemRequirementsMet(inventory))
             {
                return false;
             }

            return true;


        }

        /// <summary>
        /// Applies all outcomes attached to this choice.
        /// </summary>
public void ApplyOutcomes(QuestManager questManager)
{
    if (outcomes == null)
    {
        return;
    }

    foreach (DialogueOutcome outcome in outcomes)
    {
        if (outcome == null)
        {
            continue;
        }

        outcome.Apply(questManager);
    }
}

        private bool AreStatRequirementsMet(
    CharacterStats characterStats)
        {
        if (statRequirements == null ||
        statRequirements.Count == 0)
    {
        return true;
    }

    if (characterStats == null)
    {
        return false;
    }

    foreach (StatRequirement requirement in statRequirements)
    {
        if (requirement == null)
        {
            continue;
        }

        if (!requirement.IsMetBy(characterStats))
        {
            return false;
        }
    }

    return true;
}

private bool AreItemRequirementsMet(
    Inventory inventory)
{
    if (itemRequirements == null ||
        itemRequirements.Count == 0)
    {
        return true;
    }

    if (inventory == null)
    {
        return false;
    }

    foreach (ItemRequirement requirement in itemRequirements)
    {
        if (requirement == null)
        {
            continue;
        }

        if (!requirement.IsMetBy(inventory))
        {
            return false;
        }
    }

    return true;
}

        /// <summary>
        /// Gets choice text including visible requirement labels.
        /// </summary>
        public string GetDisplayText()
        {
            List<string> requirementTexts =
           new List<string>();

           if (statRequirements != null)
    {
        foreach (StatRequirement requirement in statRequirements)
        {
            if (requirement == null)
            {
                continue;
            }

            requirementTexts.Add(
                requirement.GetDisplayText());
        }
    }

    if (itemRequirements != null)
    {
        foreach (ItemRequirement requirement in itemRequirements)
        {
            if (requirement == null)
            {
                continue;
            }

            requirementTexts.Add(
                requirement.GetDisplayText());
        }
    }

    if (requirementTexts.Count == 0)
    {
        return choiceText;
    }

    return $"{string.Join(" ", requirementTexts)} {choiceText}";
}
        
    }
}