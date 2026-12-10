using UnityEngine;
using SteamAndWand.Interaction;
using SteamAndWand.Dialogue;


namespace SteamAndWand.World
{

    /// <summary>
    /// Represents a simple NPC that displays dialogue when interacted with.
    /// </summary>
public class NPCInteractable : BaseInteractable
    {
        [Header("Diologue")]
        [SerializeField] DialogueConversation conversation;

        [SerializeField] DialogueController dialogueController;

        /// <summary>
        /// Displays this NPC's current dialogue.
        /// </summary>

        public override void Interact(GameObject interactingObject)
        {
           if(dialogueController == null)
            {
                Debug.LogWarning($"{name} does not have a DialogueController assinged");

                return;
            }

            if(conversation == null)
            {
                Debug.LogWarning($"{name} does not have a conversation assinged");

                return;
            }
                dialogueController.StartConversation(conversation);

        }
    }
}


