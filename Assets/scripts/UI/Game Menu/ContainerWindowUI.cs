using SteamAndWand.Items;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SteamAndWand.UI
{

     /// <summary>
    /// Displays a two-sided inventory window for moving items
    /// between a container and the player.
    /// </summary>
   public class ContainerWindowUI : MonoBehaviour
    {
        [Header("Root")]
        [SerializeField] private GameObject WindowRoot;

        [SerializeField] private TMP_Text containerTitleText; 

        [SerializeField] private Button closeButton;

        [Header("Inventory List")]
        [SerializeField] private InventoryListUI containerInventoryLisy;

        [SerializeField] private InventoryListUI playerInventoryList;

        private Inventory playerInventory;
        private Inventory containerInventory;

        private void Awake()
        {
            if(WindowRoot != null)
            {
                WindowRoot.SetActive(false);
            }
            if(closeButton != null)
            {
                closeButton.onClick.AddListener(Close);
            }
            if(containerInventoryLisy != null)
            {
                containerInventoryLisy.ItemClicked +=  TransferFromContainerToPlayer;
            }
            if(playerInventoryList != null)
            {
                playerInventoryList.ItemClicked += TransferFromPlayerToContainer;
            }
        }

       private void OnDestroy()
        {
            if(closeButton != null)
            {
                closeButton.onClick.RemoveListener(Close);
            }
            if(containerInventoryLisy != null)
            {
                containerInventoryLisy.ItemClicked -= TransferFromContainerToPlayer;
            }
            if(playerInventoryList != null)
            {
                playerInventoryList.ItemClicked -= TransferFromPlayerToContainer;
            }
        }

         /// <summary>
        /// Opens the container window for the given inventories.
        /// </summary>
        public void Open(
            Inventory player,
            Inventory container,
            string containerName)
        {
            playerInventory = player;
            containerInventory = container;

            if(WindowRoot != null)
            {
                WindowRoot.SetActive(true);
            }
            if(containerTitleText != null)
            {
                containerTitleText.text = containerName;
            }

            if(containerInventoryLisy != null)
            {
                containerInventoryLisy.DesplayInventory(containerInventory);
            }
            if(playerInventoryList != null)
            {
                playerInventoryList.DesplayInventory(playerInventory);
            }
        }

        /// <summary>
        /// Closes the container window.
        /// </summary>
        public void Close()
        {
            if(containerInventoryLisy != null)
            {
                containerInventoryLisy.DesplayInventory(null);
            }
            if(playerInventoryList != null)
            {
                playerInventoryList.DesplayInventory(null);
            }

            playerInventory = null;
            containerInventory = null;

            if(WindowRoot != null)
            {
                WindowRoot.SetActive(false);
            }

        }

        private void TransferFromContainerToPlayer(
            ItemDefinition item,
            int quantity)
        {
            InventoryUtilities.TransferItem(
                containerInventory,
                playerInventory,
                item,
                quantity);
        }

        private void TransferFromPlayerToContainer(
            ItemDefinition item,
            int quantity)
        {
            InventoryUtilities.TransferItem(
                playerInventory, 
                containerInventory, 
                item, 
                quantity);
        }


    } 
}



