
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
        [SerializeField] private GameObject gameMenuRoot;

        [Header("Content Panels")]
        [SerializeField] private GameObject inventoryPanel;
        [SerializeField] private GameObject questPanel;
        [SerializeField] private GameObject mapPanel;
        [SerializeField] private GameObject characterPanel; 

        [Header("Navigation Buttons")]
        [SerializeField] private Button invintoryButton;
        [SerializeField] private Button questButton;
        [SerializeField] private Button mapButton;

        [SerializeField] private Button characterButton;

        [SerializeField] private Button closeButton;

        [Header("Behaviour")]
        [SerializeField] private GameMenuTab defaultTab = GameMenuTab.Inventory;

        [SerializeField] private bool pauseGameWhenOpen = true;

        

        private GameMenuTab currentTab;
        private float previouseTimeScale = 1f; 

        /// <summary>
        /// Gets whether the game menu is currently visible.
        /// </summary>
        public bool isOpen => gameMenuRoot != null && gameMenuRoot.activeSelf;

        /// <summary>
        /// Gets the currently selected menu section.
        /// </summary>
        public GameMenuTab CurrentTab => currentTab;

        void Awake()
        {
            RegisterButtonListeners();

            if(gameMenuRoot != null)
            {
                gameMenuRoot.SetActive(false);
            }
        }

        void Update()
        {
            if(Keyboard.current == null)
            {
                return;
            }

            if(Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                if(isOpen)
                {
                    CloseMenu();
                }
                return;
            }

            if(Keyboard.current.iKey.wasPressedThisFrame)
            {
                OpenMenu(GameMenuTab.Inventory);
            }
             if(Keyboard.current.jKey.wasPressedThisFrame)
            {
                OpenMenu(GameMenuTab.Quests);
            }
             if(Keyboard.current.cKey.wasPressedThisFrame)
            {
                OpenMenu(GameMenuTab.Character);
            }
             if(Keyboard.current.mKey.wasPressedThisFrame)
            {
                OpenMenu(GameMenuTab.Map);
            }
        }

        void OnDestroy()
        {
            RemovrButtonListeners();
             // Prevent the game from remaining paused if this object is destroyed.
             if(pauseGameWhenOpen && Time.timeScale == 0f)
            {
                Time.timeScale = previouseTimeScale;
            }
        }

        /// <summary>
        /// Opens the game menu on the requested tab.
        /// </summary>
        /// <param name="tab">The tab that should be displayed.</param>
        public void OpenMenu(GameMenuTab tab)
        {
            if(gameMenuRoot == null)
            {
                Debug.LogWarning(" the game menu could not open because no menu root is assinged");

                return;
            }

            bool wasAlredyOpen = isOpen;

            gameMenuRoot.SetActive(true);
            ShowTab(tab);

            if(pauseGameWhenOpen && !wasAlredyOpen)
            {
                previouseTimeScale = Time.timeScale;
                Time.timeScale = 0f;
            }
            
        }

        /// <summary>
        /// Closes the game menu.
        /// </summary>
        public void CloseMenu()
        {
            if(gameMenuRoot != null)
            {
                gameMenuRoot.SetActive(false);
            }

            if(pauseGameWhenOpen)
            {
                Time.timeScale = previouseTimeScale;
            }
        }

         /// <summary>
        /// Displays one menu section and hides the others.
        /// </summary>
        /// <param name="tab">The section that should be displayed.</param>
        public void ShowTab(GameMenuTab tab)
        {
            currentTab = tab;

            SetPanelActive(inventoryPanel, tab == GameMenuTab.Inventory);
            SetPanelActive(questPanel, tab == GameMenuTab.Quests);
            SetPanelActive(characterPanel, tab == GameMenuTab.Character);
            SetPanelActive(mapPanel, tab == GameMenuTab.Map);
        }

        private void RegisterButtonListeners()
        {
            if(invintoryButton != null)
            {
                invintoryButton.onClick.AddListener(OpenInventory);
            }

             if(questButton != null)
            {
               questButton.onClick.AddListener(OpenQuests);
            }

             if(characterButton != null)
            {
                characterButton.onClick.AddListener(OpenCharacter);
            }

             if(mapButton != null)
            {
                mapButton.onClick.AddListener(OpenMap);
            }

             if(closeButton != null)
            {
                closeButton.onClick.AddListener(CloseMenu);
            }
        }

        private void RemovrButtonListeners()
        {
             if(invintoryButton != null)
            {
                invintoryButton.onClick.RemoveListener(OpenInventory);
            }

             if(questButton != null)
            {
               questButton.onClick.RemoveListener(OpenQuests);
            }

             if(characterButton != null)
            {
                characterButton.onClick.RemoveListener(OpenCharacter);
            }

             if(mapButton != null)
            {
                mapButton.onClick.RemoveListener(OpenMap);
            }

             if(closeButton != null)
            {
                closeButton.onClick.RemoveListener(CloseMenu);
            }
        }

        private void OpenInventory()
            {
            OpenMenu(GameMenuTab.Inventory);
            }

        private void OpenQuests()
            {
            OpenMenu(GameMenuTab.Quests);
            }
            private void OpenCharacter()
            {
            OpenMenu(GameMenuTab.Character);
            }

            

            private void OpenMap()
            {
            OpenMenu(GameMenuTab.Map);
            }
        
        private void SetPanelActive(GameObject panel, bool isActive)
        {
            if(panel != null)
            {
                panel.SetActive(isActive);
            }
        }


    }
}



