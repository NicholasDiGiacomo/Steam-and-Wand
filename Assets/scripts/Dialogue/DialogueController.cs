using UnityEngine;
using TMPro;
using UnityEngine.UI;

namespace SteamAndWand.Dialogue
{
     /// <summary>
    /// Controls the dialogue interface and advances active conversations.
    /// </summary>
    public class DialogueController : MonoBehaviour
    {
        [Header("UI Refrence")]
        [SerializeField] private GameObject dialougeBlocker;
        

        [SerializeField] private TMP_Text speekerText;
        [SerializeField] private TMP_Text dialougeText;
        [SerializeField] private Button continueButton;

        private DialogueConversation currentConversation;
        private int currentLineIndex;

        public bool IsDiolougeOpen => dialougeBlocker != null && dialougeBlocker.activeSelf;

        /// <summary>
        /// Gets whether a conversation is currently displayed.
        /// </summary>
        private void Awake()
        {
            if(dialougeBlocker != null)
            {
                dialougeBlocker.SetActive(false);
            }
            if(continueButton != null)
            {
                continueButton.onClick.AddListener(AdvanceDialogue);
            }
        }

       private void OnDestroy()
        {
            if(continueButton != null)
            {
                continueButton.onClick.RemoveListener(AdvanceDialogue);
            }
        }


    /// <summary>
        /// Begins displaying a conversation from its first line.
        /// </summary>
        /// <param name="conversation">
        /// The conversation that should be displayed.
        /// </param>
        public void StartDialogue(DialogueConversation conversation)
        {
            if(conversation == null || conversation.LineCount == 0)
            {
                Debug.LogWarning("dialogue could not start because conversation has no lines");
                return;
            }

            currentConversation = conversation;
            currentLineIndex = 0;

            dialougeBlocker.SetActive(true);
            DisplayCurrentLine();
        }


        /// <summary>
        /// Advances to the next line or closes the conversation.
        /// </summary>
        public void AdvanceDialogue()
        {
            if(currentConversation == null)
            {
                return;
            }

            currentLineIndex++;
            
            if(currentLineIndex >= currentConversation.LineCount)
            {
                EndDialogue();
                return;
            }

            DisplayCurrentLine();
        }

        public void EndDialogue()
        {
            currentConversation = null;
            currentLineIndex = 0;

            if(speekerText != null)
            {
                speekerText.text = string.Empty;
            }

            if(dialougeText != null)
            {
                dialougeText.text = string.Empty;
            }

            if(dialougeBlocker != null)
            {
                dialougeBlocker.SetActive(false);
            }
        }

        private void DisplayCurrentLine()
        {
            DialogueLine currentLine = currentConversation.GetLine(currentLineIndex);

            if(currentLine == null)
            {
                EndDialogue();
                return;
            }

            speekerText.text = currentLine.SpaekerName;
            dialougeText.text = currentLine.DialogueText;

            bool isFinalLine = currentLineIndex == currentConversation.LineCount - 1;

            TMP_Text buttonText = continueButton.GetComponentInChildren<TMP_Text>();


            if(buttonText != null)
            {
                buttonText.text = isFinalLine ? "Close" : "Continue";
            }
        }

    }
}



