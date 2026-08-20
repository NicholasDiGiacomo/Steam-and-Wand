

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;


namespace SteamAndWand.UI
{
    /// <summary>
    /// Opens, closes, and switches between sections of the game menu.
    /// </summary>
    public class GameMenuController : MonoBehaviour
    {
        [Header("Menu Root")]
        [SerializeField]
        private GameObject gameMenuRoot;

        [Header("Content Panels")]
        [SerializeField]
        private GameObject inventoryPanel;

        [SerializeField]
        private GameObject questPanel;

        [SerializeField]
        private GameObject characterPanel;

        [SerializeField]
        private GameObject mapPanel;
        [SerializeField]
        private GameObject systemPanel;

        [Header("Behaviour")]
        [SerializeField]
        private GameMenuTab defaultTab = GameMenuTab.Inventory;

        [SerializeField]
        private bool pauseGameWhenOpen = true;

        private GameMenuTab currentTab;
        private float previousTimeScale = 1f;

        /// <summary>
        /// Gets whether the game menu is currently visible.
        /// </summary>
        public bool IsOpen =>
            gameMenuRoot != null &&
            gameMenuRoot.activeSelf;

        /// <summary>
        /// Gets the currently selected menu section.
        /// </summary>
        public GameMenuTab CurrentTab => currentTab;

        

        void Awake()
        {
            if(gameMenuRoot != null)
            {
                gameMenuRoot.SetActive(false);
            }

           HideAllPanels();
           currentTab = defaultTab;
        }

        void Update()
        {
            if(Keyboard.current == null)
            {
                return;
            }

            if(Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                if(IsOpen)
                {
                    CloseMenu();
                }
                return;
            }

            if(Keyboard.current.iKey.wasPressedThisFrame)
            {
                ToggleMenu(GameMenuTab.Inventory);
            }
             if(Keyboard.current.jKey.wasPressedThisFrame)
            {
                ToggleMenu(GameMenuTab.Quests);
            }
             if(Keyboard.current.cKey.wasPressedThisFrame)
            {
                ToggleMenu(GameMenuTab.Character);
            }
             if(Keyboard.current.mKey.wasPressedThisFrame)
            {
                ToggleMenu(GameMenuTab.Map);
            }
            if(Keyboard.current.oKey.wasPressedThisFrame)
            {
                ToggleMenu(GameMenuTab.System);
            }
        }

        void OnDestroy()
        {
            
             if(pauseGameWhenOpen && Time.timeScale == 0f)
            {
                Time.timeScale = previousTimeScale;
            }
        }

        /// <summary>
        /// Opens the game menu on the requested tab.
        /// </summary>
        
        public void OpenMenu(GameMenuTab tab)
        {
            if(gameMenuRoot == null)
            {
                Debug.LogWarning(" the game menu could not open because no menu root is assinged");

                return;
            }

            if(gameMenuRoot != null)
            {
                gameMenuRoot.SetActive(true);
            }

            

             bool wasAlredyOpen = IsOpen;

             
            

             if(pauseGameWhenOpen && !wasAlredyOpen)
             {
                 previousTimeScale = Time.timeScale;
               Time.timeScale = 0f;
            }
            gameMenuRoot.SetActive(true);

            currentTab = tab;
            ShowTab(tab);
            
        }

        /// <summary>
        /// Closes the game menu.
        /// </summary>
        public void CloseMenu()
{
    HideAllPanels();

    if (gameMenuRoot != null)
    {
        gameMenuRoot.SetActive(false);
    }

    if (pauseGameWhenOpen)
    {
        Time.timeScale = previousTimeScale;
    }
}
        public void ToggleMenu(GameMenuTab tab)
        {
            if(IsOpen && currentTab == tab)
            {
                CloseMenu();
                return;
            }

            OpenMenu(tab);
        }
        /// <summary>
        /// Displays one menu section and hides the others.
        /// </summary>
         public void ShowTab(GameMenuTab tab)
        {
            currentTab = tab;

            SetPanelActive(
                inventoryPanel,
                 tab == GameMenuTab.Inventory);

            SetPanelActive(
                questPanel, 
                tab == GameMenuTab.Quests);

            SetPanelActive(
                characterPanel,
                 tab == GameMenuTab.Character);

            SetPanelActive(
                mapPanel, 
                 tab == GameMenuTab.Map);

            SetPanelActive(
                systemPanel,
                 tab == GameMenuTab.System);
        }

        private void ShowPanelTab(GameMenuTab tab)
        {
           if(inventoryPanel != null)
            {
                inventoryPanel.SetActive(tab == GameMenuTab.Inventory);
            }
            if(questPanel != null)
            {
                questPanel.SetActive(tab == GameMenuTab.Quests);
            }
            if(characterPanel != null)
            {
                characterPanel.SetActive(tab == GameMenuTab.Character);
            }
            if(mapPanel != null)
            {
                mapPanel.SetActive(tab == GameMenuTab.Map);
            }
        }

           /// <summary>
        /// Opens or toggles the inventory tab.
        /// </summary>
        public void ToggleInventoryTab()
        {
            ToggleMenu(GameMenuTab.Inventory);
        }

        /// <summary>
        /// Opens or toggles the quest tab.
        /// </summary>
        public void ToggleQuestTab()
        {
            ToggleMenu(GameMenuTab.Quests);
        }

        /// <summary>
        /// Opens or toggles the character tab.
        /// </summary>
        public void ToggleCharacterTab()
        {
            ToggleMenu(GameMenuTab.Character);
        }

        /// <summary>
        /// Opens or toggles the map tab.
        /// </summary>
        public void ToggleMapTab()
        {
            ToggleMenu(GameMenuTab.Map);
        }

        /// <summary>
        /// Opens or toggles the system menu tab.
        /// </summary
        public void ToggleSystemTab()
        {
            ToggleMenu(GameMenuTab.System);
        }

        private void HideAllPanels()
        {
            SetPanelActive(inventoryPanel, false);
            SetPanelActive(questPanel, false);
            SetPanelActive(characterPanel, false);
            SetPanelActive(mapPanel, false);
            SetPanelActive(systemPanel, false);
        }
        private void SetPanelActive(
            GameObject panel,
             bool isActive)
        {
            if(panel != null)
            {
                panel.SetActive(isActive);
            }
        }
        

        
    }
}



