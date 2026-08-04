using UnityEngine;
using SteamAndWand.Interaction;

namespace SteamAndWand.Player
{
    [RequireComponent(typeof(PlayerMovement))]
    public class PlayerInteraction : MonoBehaviour
    {
        [SerializeField] private PlayerMovement movement;

        private IInteractable currentTarget;

        private void Awake()
        {
            if (movement == null)
            {
                movement = GetComponent<PlayerMovement>();
            }
        }

        private void Update()
        {
            CheckInteractionRange();
        }

        /// <summary>
        /// Begins moving toward and interacting with a target.
        /// </summary>
        /// <param name="target">
        /// The interactable object selected by the player.
        /// </param>
        public void BeginInteraction(IInteractable target)
        {
            if (target == null)
            {
                return;
            }

            currentTarget = target;

            if (target.IsWithinInteractionRange(transform.position))
            {
                PerformInteraction();
                return;
            }

            bool foundPoint = target.TryGetInteractionPoint(
                movement.Agent,
                transform.position,
                out Vector3 interactionPoint);

            if (!foundPoint)
            {
                Debug.LogWarning(
                    "No reachable interaction point was found.");

                currentTarget = null;
                return;
            }

            movement.MoveTo(interactionPoint);
        }

        /// <summary>
        /// Cancels the currently pending interaction.
        /// </summary>
        public void CancelInteraction()
        {
            currentTarget = null;
        }

        private void CheckInteractionRange()
        {
            if (currentTarget == null)
            {
                return;
            }

            if (currentTarget.IsWithinInteractionRange(transform.position))
            {
                PerformInteraction();
            }
        }

        private void PerformInteraction()
        {
            if (currentTarget == null)
            {
                return;
            }

            IInteractable targetToUse = currentTarget;
            currentTarget = null;

            movement.StopMovement();
            targetToUse.Interact(gameObject);
            
        }
    }
}