using UnityEngine;
using SteamAndWand.World;
using SteamAndWand.Interaction;
using System;


namespace SteamAndWand.World
{
     /// <summary>
    /// Represents a crafting station that will eventually open
    /// the crafting interface.
    /// </summary>
    public class WorkbenchInteractable : BaseInteractable
    {
        [Header("Workbench")]
        [SerializeField] private String stationName = "workbench";

        public override void Interact(GameObject interactingObject)
        {
            Debug.Log("${stationName}: not yet developed");
        }
    }
}


