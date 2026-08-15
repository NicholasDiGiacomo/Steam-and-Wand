using UnityEngine;
using UnityEngine.AI;

namespace SteamAndWand.Interaction
{
/// <summary>
    /// Defines the operations required for an object to participate
    /// in the player interaction system.
    /// </summary>
    public interface IInteractable
    {
        /// <summary>
        /// Gets the display name/action shown to the player when hovering this interactable.
        /// </summary>
        string InteractionName { get; }
        /// <summary>
        /// Gets the maximum distance from which the object can be used.
        /// </summary>
        public float InteractionRange { get; }

        

        /// <summary>
        /// Performs the object's interaction behaviour.
        /// </summary>
       void Interact(GameObject interactingObject);
    /// <summary>
    /// Determines whether the player is currently close enough
    /// to interact with this object.
    /// </summary>
    /// <param name="playerPosition"></param>
    /// <returns>
    /// True when the player is within interaction range.
    /// </returns>
        bool IsWithinInteractionRange(Vector3 playerPosition);

         /// <summary>
        /// Attempts to find a reachable NavMesh position near the object.
        /// </summary>
        /// <param name="agent">
        /// The NavMeshAgent that will travel to the interaction point.
        /// </param>
        /// <param name="playerPosition">
        /// The player's current world position.
        /// </param>
        /// <param name="interactionPoint">
        /// The reachable point selected for the interaction.
        /// </param>
        /// <returns>
        /// True if a complete path to a suitable point was found.
        /// </returns>
        bool TryGetInteractionPoint(
    NavMeshAgent agent,
    Vector3 playerPosition,
    out Vector3 interactionPoint);
    }
}

