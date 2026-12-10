using System.Collections.Generic;
using UnityEngine;

namespace SteamAndWand.Dialogue
{
    /// <summary>
    /// A dialogue conversation asset containing branching dialogue nodes.
    /// </summary>
    [CreateAssetMenu(
        fileName = "New Dialogue Conversation",
        menuName = "Steam and Wand/Dialogue/Conversation")]
    public class DialogueConversation : ScriptableObject
    {
        [SerializeField]
        private List<DialogueNode> nodes =
            new List<DialogueNode>();

        [SerializeField]
        private int startNodeIndex;

        /// <summary>
        /// Gets the dialogue nodes in this conversation.
        /// </summary>
        public IReadOnlyList<DialogueNode> Nodes => nodes;

        /// <summary>
        /// Gets the starting node index.
        /// </summary>
        public int StartNodeIndex => startNodeIndex;

        /// <summary>
        /// Gets whether this conversation has at least one node.
        /// </summary>
        public bool HasNodes =>
            nodes != null &&
            nodes.Count > 0;

        /// <summary>
        /// Gets a node by index.
        /// </summary>
        public DialogueNode GetNode(int index)
        {
            if (nodes == null ||
                index < 0 ||
                index >= nodes.Count)
            {
                return null;
            }

            return nodes[index];
        }
    }
}