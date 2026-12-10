using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using SteamAndWand.Characters;
using SteamAndWand.Items;
using SteamAndWand.Quests;

namespace SteamAndWand.Dialogue
{
    /// <summary>
    /// Controls displaying dialogue conversations and player choices.
    /// </summary>
    public class DialogueController : MonoBehaviour
    {
        [Header("UI References")]

         
        [SerializeField]
        private GameObject dialogueRoot;

        [SerializeField]
        private TMP_Text speakerText;

        [SerializeField]
        private TMP_Text dialogueText;

        [SerializeField]
        private Button continueButton;

        [SerializeField]
        private Transform choiceButtonContainer;

        [SerializeField]
        private Button choiceButtonPrefab;

        [Header("Character References")]
        [SerializeField]
        private CharacterStats playerStats;

        [SerializeField]
        private Inventory playerInventory; 

        [SerializeField]
        private QuestManager questManager;

        private DialogueConversation currentConversation;
        private int currentNodeIndex;
        private int currentLineIndex;

        private readonly List<Button> spawnedChoiceButtons =
            new List<Button>();

        private void Awake()
        {
            if (continueButton != null)
            {
                continueButton.onClick.AddListener(ContinueDialogue);
            }

            HideDialogue();
        }

        private void OnDestroy()
        {
            if (continueButton != null)
            {
                continueButton.onClick.RemoveListener(ContinueDialogue);
            }
        }

        
/// Starts a conversation at its default or requested node.
/// </summary>
public void StartConversation(
    DialogueConversation conversation,
    int? startingNodeIndex = null)
{
    if (conversation == null || !conversation.HasNodes)
    {
        Debug.LogWarning(
            "Cannot start an empty conversation.");
        return;
    }

    int nodeIndex =
        startingNodeIndex ?? conversation.StartNodeIndex;

    if (conversation.GetNode(nodeIndex) == null)
    {
        Debug.LogWarning(
            $"Invalid dialogue starting node: {nodeIndex}");
        return;
    }

    currentConversation = conversation;
    currentNodeIndex = nodeIndex;
    currentLineIndex = 0;

    if (dialogueRoot != null)
    {
        dialogueRoot.SetActive(true);
    }

    ShowCurrentLine();
}

        private void ContinueDialogue()
        {
            DialogueNode currentNode =
                GetCurrentNode();

            if (currentNode == null)
            {
                HideDialogue();
                return;
            }

            currentLineIndex++;

            if (currentLineIndex < currentNode.Lines.Count)
            {
                ShowCurrentLine();
                return;
            }

            ShowChoicesOrEnd();
        }

        private void ShowCurrentLine()
        {
            ClearChoiceButtons();

            DialogueNode currentNode =
                GetCurrentNode();

            if (currentNode == null ||
                currentNode.Lines.Count == 0)
            {
                ShowChoicesOrEnd();
                return;
            }

            DialogueLine line =
                currentNode.Lines[currentLineIndex];

            if (speakerText != null)
            {
                speakerText.text =
                    line.SpeakerName;
            }

            if (dialogueText != null)
            {
                dialogueText.text =
                    line.Text;
            }

            if (continueButton != null)
            {
                continueButton.gameObject.SetActive(true);
            }
        }

        private void ShowChoicesOrEnd()
        {
            DialogueNode currentNode =
                GetCurrentNode();

            if (continueButton != null)
            {
                continueButton.gameObject.SetActive(false);
            }

            if (currentNode == null ||
                currentNode.Choices == null ||
                currentNode.Choices.Count == 0)
            {
                HideDialogue();
                return;
            }

            CreateChoiceButtons(currentNode);
        }

        
        private void CreateChoiceButtons(DialogueNode node)
{
    ClearChoiceButtons();

    

    foreach (DialogueChoice choice in node.Choices)
    {
        if (choice == null)
        {
            continue;
        }

        bool requirementsMet =
    choice.AreRequirementsMet(
        playerStats,
        playerInventory);
       
        if (!requirementsMet &&
            choice.HideIfRequirementsNotMet)
        {
            continue;
        }

        Button button =
            Instantiate(
                choiceButtonPrefab,
                choiceButtonContainer);

        TMP_Text buttonText =
            button.GetComponentInChildren<TMP_Text>();

        if (buttonText != null)
        {
            buttonText.text =
                choice.GetDisplayText();
        }

        button.interactable =
            requirementsMet;

        DialogueChoice capturedChoice =
            choice;

        button.onClick.AddListener(
            () => SelectChoice(capturedChoice));

        spawnedChoiceButtons.Add(button);
    }
}

        private void SelectChoice(
            DialogueChoice choice)
        {
            if (choice == null)
            {
                HideDialogue();
                return;
            }

            choice.ApplyOutcomes(questManager);

            if (choice.EndsConversation)
            {
                HideDialogue();
                return;
            }

            DialogueNode nextNode =
                currentConversation.GetNode(
                    choice.NextNodeIndex);

            if (nextNode == null)
            {
                HideDialogue();
                return;
            }

            currentNodeIndex =
                choice.NextNodeIndex;

            currentLineIndex = 0;

            ShowCurrentLine();
        }

        private DialogueNode GetCurrentNode()
        {
            if (currentConversation == null)
            {
                return null;
            }

            return currentConversation.GetNode(
                currentNodeIndex);
        }

        private void HideDialogue()
        {
            ClearChoiceButtons();

            currentConversation = null;
            currentNodeIndex = 0;
            currentLineIndex = 0;

            if (dialogueRoot != null)
            {
                dialogueRoot.SetActive(false);
            }
        }

        private void ClearChoiceButtons()
        {
            foreach (Button button in spawnedChoiceButtons)
            {
                if (button != null)
                {
                    Destroy(button.gameObject);
                }
            }

            spawnedChoiceButtons.Clear();
        }
    }
}