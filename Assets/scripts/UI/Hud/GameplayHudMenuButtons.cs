using UnityEngine;
using UnityEngine.UI;

namespace SteamAndWand.UI
{
    /// <summary>
    /// Connects gameplay HUD menu buttons to the game menu controller.
    /// </summary>
    public class GameplayHudMenuButtons : MonoBehaviour
    {
        [Header("Menu Controller")]
        [SerializeField]
        private GameMenuController gameMenuController;

        [Header("Buttons")]
        [SerializeField]
        private Button inventoryButton;
        [SerializeField]
        private Button questButton;
        [SerializeField]
        private Button characterButton;
        [SerializeField]
        private Button mapButton;
        [SerializeField]
        private Button systemButton;
        void Awake()
        {
            if(inventoryButton != null)
            {
                inventoryButton.onClick.AddListener(OpenInventory);
            }
            if(questButton != null)
            {
                questButton.onClick.AddListener(OpenQuest);
            }
            if(characterButton != null)
            {
                characterButton.onClick.AddListener(OpenCharacter);
            }
            if(mapButton != null)
            {
                mapButton.onClick.AddListener(OpenMap);
            }
            if(systemButton != null)
            {
                systemButton.onClick.AddListener(OpenSystem);
            }
        }

        void OnDestroy()
        {
            if(inventoryButton != null)
            {
                inventoryButton.onClick.RemoveListener(OpenInventory);
            }
            if(questButton != null)
            {
                questButton.onClick.RemoveListener(OpenQuest);
            }
            if(characterButton != null)
            {
                characterButton.onClick.RemoveListener(OpenCharacter);
            }
            if(mapButton != null)
            {
                mapButton.onClick.RemoveListener(OpenMap);
            }
            if(systemButton != null)
            {
                systemButton.onClick.RemoveListener(OpenSystem);
            }
        }

        private void OpenInventory()
        {
            if(gameMenuController != null)
            {
                gameMenuController.ToggleMenu(GameMenuTab.Inventory);
            }
        }
        private void OpenQuest()
        {
            if(gameMenuController != null)
            {
                gameMenuController.ToggleMenu(GameMenuTab.Quests);
            }
        }
        private void OpenCharacter()
        {
            if(gameMenuController != null)
            {
                gameMenuController.ToggleMenu(GameMenuTab.Character);
            }
        }
        private void OpenMap()
        {
            if(gameMenuController != null)
            {
                gameMenuController.ToggleMenu(GameMenuTab.Map);
            }
        }
        private void OpenSystem()
        {
            if(gameMenuController != null)
            {
                gameMenuController.ToggleMenu(GameMenuTab.System);
            }
        }
    }
}


