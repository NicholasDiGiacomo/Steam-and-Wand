using UnityEngine;
using SteamAndWand.Interaction;
using SteamAndWand.Items;
using System;
using SteamAndWand.UI;

namespace SteamAndWand.World
{

    /// <summary>
    /// Represents a container that can be opened once.
    /// </summary>
    public class ContainerInteractable : BaseInteractable
    {
        [Header("Container")]
        [SerializeField] string containerDisplayName = "container";
        [SerializeField] ContainerWindowUI containerWindow;
        

       
        private Inventory playerInventory;
        private Inventory containerInventory;

        protected override void Awake()
        {
            base.Awake();

            
             containerInventory = GetComponent<Inventory>();

              if (containerInventory == null)
    {
        Debug.LogWarning($"{name} has no IOnventory component.");
    }
        }

         /// <summary>
        /// Opens the container inventory window.
        /// </summary>
    public override void Interact(GameObject interactingObject)
    {
   Inventory playerInventory =
        interactingObject.GetComponent<Inventory>();

    if (playerInventory == null)
    {
       playerInventory = interactingObject.GetComponentInParent<Inventory>();
    }
    if(playerInventory == null)
            {
                Debug.LogWarning(
                    "Interactor has no Inventory component.");
                    return;
            }

    if (containerInventory == null)
    {
        Debug.LogWarning("Container has no Inventory.");
        return;
    }

    if (containerWindow == null)
            {
                Debug.LogWarning(
                    $"{name} has no ContainerWindowUI assigned.");

                return;
            }

    containerWindow.Open(
                playerInventory,
                containerInventory,
                containerDisplayName);
    }
    }
}




