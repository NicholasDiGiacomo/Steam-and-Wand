using TMPro;
using UnityEngine;
using SteamAndWand.Interaction;
using SteamAndWand.Player;

namespace SteamAndWand.UI
{
    /// <summary>
    /// Displays a small HUD prompt for the interactable currently under the cursor.
    /// </summary>
   public class InteractionPromptHudUI : MonoBehaviour
    {
        [Header("Player")]
        [SerializeField] 
        private PlayerClickController playerClickController;

        [Header("Hud")]
        [SerializeField] 
        private GameObject promptRoot;
        [SerializeField]
        private TMP_Text promptText;

        [Header("Display")]
        [SerializeField]
        private string promptPrefix = "Click ";

        void Awake()
        {
             
            SetPromptVisible(false);
            
        }

        void OnEnable()
        {
            
             if (playerClickController == null)
    {
       
        return;
        }

       

           
                playerClickController.HoveredInteractableChanged += 
                HandleHoveredInteractableChanged;
            
        }

        void OnDisable()
        {
             
             if(playerClickController == null)
            {
                 playerClickController.HoveredInteractableChanged -=
                    HandleHoveredInteractableChanged;
            }
           
        }

        private void HandleHoveredInteractableChanged(
            IInteractable interactable)
        {
            if(interactable == null)
            {
                 
                SetPromptVisible(false);
                return;
            }

           
        if (promptText == null)
    {
        Debug.LogWarning("InteractionPromptHudUI has no promptText assigned.");
        return;
    }
    promptText.text =
        $"{promptPrefix}{interactable.InteractionName}";

    SetPromptVisible(true);
            if(promptText != null)
            {
                promptText.text = $"{promptPrefix}{interactable.InteractionName}";
            }
            SetPromptVisible(true);
        }

        private void SetPromptVisible(bool isVisible)
        {
           

             if (promptRoot == null)
    {
        Debug.LogWarning("InteractionPromptHudUI has no promptRoot assigned.");
        return;
    }

    promptRoot.SetActive(isVisible);
            if(promptRoot != null)
            {
                promptRoot.SetActive(isVisible);
            }
        }
    }
}
    



