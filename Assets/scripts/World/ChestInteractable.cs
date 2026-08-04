using UnityEngine;
using SteamAndWand.Interaction;
using SteamAndWand.Items;
using System;

namespace SteamAndWand.World
{
    /// <summary>
    /// Represents a container that can be opened once.
    /// </summary>
    public class ChestInteractable : BaseInteractable
    {
        [Header("Chest")]
        [SerializeField] private ItemDefinition item;

        private bool isOpen;
        private Inventory playerInventory;

        protected override void Awake()
        {
            base.Awake();

            playerInventory = FindFirstObjectByType<Inventory>();
        }


        /// <summary>
        /// Opens the chest and awards its contents.
        /// </summary>
        public override void Interact(GameObject interactingObject)
{
    Inventory inventory =
        interactingObject.GetComponent<Inventory>();

    if (inventory == null)
    {
        Debug.LogWarning(
            "Interactor has no inventory.");
        return;
    }
    if (isOpen)
{
    Debug.Log("The chest is empty.");
    return;
}

    inventory.AddItem(item);

    Debug.Log(
        $"Picked up {item.DisplayName}");
}
    }
}




