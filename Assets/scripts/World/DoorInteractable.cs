using UnityEngine;
using SteamAndWand.Interaction;
using UnityEngine.AI;

namespace SteamAndWand.World
{
     /// <summary>
    /// Represents a door that toggles between open and closed states.
    /// </summary>
    public class DoorInteractable : BaseInteractable
    {
        [Header("Door")]
        [SerializeField] private Transform doorPivot;

        [SerializeField] private float openAngle = 90f;
        [SerializeField] private NavMeshObstacle navMeshObstacle;
        //[SerializeField] private Collider doorCollider;

        private bool isOpen;
        private Quaternion closedRotation;
        private Quaternion openRotation;

        protected override void Awake()
        {
            base.Awake();

            if(doorPivot == null)
            {
                doorPivot = transform;
            }

            if(navMeshObstacle == null)
            {
                navMeshObstacle = GetComponentInChildren<NavMeshObstacle>();
            }

            // if(doorCollider == null)
            // {
            //     doorCollider = doorPivot.GetComponentInChildren<Collider>();
            // }

            closedRotation = doorPivot.localRotation;

            openRotation = closedRotation * Quaternion.Euler(0f, openAngle, 0f);
        }


        public override void Interact(GameObject interactor)
        {
            isOpen = !isOpen;

            doorPivot.localRotation = isOpen ? openRotation : closedRotation;

            if(navMeshObstacle != null)
            {
                navMeshObstacle.enabled = !isOpen;
            }

            // if(doorCollider != null)
            // {
            //     doorCollider.enabled = !isOpen;
            // }

            Debug.Log(isOpen ? "Door open." : "door Closed.");
        }

    }
}



