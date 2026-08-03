using UnityEngine;


namespace SteamAndWand.Dialogue
{
     /// <summary>
    /// Stores an ordered collection of dialogue lines.
    /// </summary>
    [CreateAssetMenu(fileName = "new dialogue", menuName = "Steam and wand/Dialogue/Conversation")]

    public class DialogueConversation : ScriptableObject
    {
        [SerializeField] private DialogueLine[] lines;

        /// <summary>
        /// Gets the number of lines in this conversation.
        /// </summary>
        public int LineCount => lines == null ? 0 : lines.Length;

        /// <summary>
        /// Gets a dialogue line at the requested index.
        /// </summary>
        /// <param name="index">The line's position in the conversation.</param>
        /// <returns>The requested dialogue line.</returns>
        public DialogueLine GetLine(int index)
        {
            if(lines == null || index < 0 || index >= lines.Length)
            {
                return null;
            }

            return lines[index];
        }
    }
}


