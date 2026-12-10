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

        [SerializeField, TextArea (2, 6 )] private String text;

/// <summary>
/// gets name diplayed for speakers name
/// </summary>
        public String SpeakerName => speakerName;
/// <summary>
/// gets the diolouge displayed to the player
/// </summary>
        public String Text => text;
    }
}


