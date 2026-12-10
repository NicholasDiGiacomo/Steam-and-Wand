using System;
using System.Collections.Generic;
using UnityEngine;

namespace SteamAndWand.Dialogue
{
    /// <summary>
    /// A section of dialogue containing one or more lines and optional player choices.
    /// </summary>
    [Serializable]
    public class DialogueNode
    {
        [SerializeField]
        private string nodeName;

        [SerializeField]
        private List<DialogueLine> lines =
            new List<DialogueLine>();

        [SerializeField]
        private List<DialogueChoice> choices =
            new List<DialogueChoice>();

        /// <summary>
        /// Gets the editor-friendly name of this node.
        /// </summary>
        public string NodeName => nodeName;

        /// <summary>
        /// Gets the dialogue lines in this node.
        /// </summary>
        public IReadOnlyList<DialogueLine> Lines => lines;

        /// <summary>
        /// Gets the player choices available after this node's lines.
        /// </summary>
        public IReadOnlyList<DialogueChoice> Choices => choices;
    }
}