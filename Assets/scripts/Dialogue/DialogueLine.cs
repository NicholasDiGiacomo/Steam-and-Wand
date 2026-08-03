using System;
using UnityEngine;

namespace SteamAndWand.Dialogue
{
    /// <summary>
    /// Contains one line of dialogue and the name of its speaker.
    /// </summary>
    
    [Serializable] public class DialogueLine
    {
        [SerializeField] private String speakerName;

        [SerializeField, TextArea (2, 6 )] private String dialogueText;

/// <summary>
/// gets name diplayed for speakers name
/// </summary>
        public String SpaekerName => speakerName;
/// <summary>
/// gets the diolouge displayed to the player
/// </summary>
        public String DialogueText => dialogueText;
    }
}


