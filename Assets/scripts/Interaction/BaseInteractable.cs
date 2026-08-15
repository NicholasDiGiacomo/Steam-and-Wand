using NUnit.Framework;
using UnityEngine;
using UnityEngine.AI;

namespace SteamAndWand.Interaction
{
    /// <summary>
    /// Provides shared interaction-range and NavMesh approach-point behaviour
    /// for objects that the player can interact with.
    /// </summary>
    public class BaseInteractable : 
    MonoBehaviour, 
    IInteractable,
    IHighlightable
    {
        [Header("Interaction")]
        [SerializeField]
        private string interactionName = "Interactable Object";

        [SerializeField]
        private float interactionRange = 2f;

        [Header("Approach Point Search")]
        [SerializeField, UnityEngine.Range(4, 32)]
        private int sampleCount = 16;

        [SerializeField]
        private float navMeshSampleDistance = 1f;

        [Header("Highlight")]
        [SerializeField] private Renderer[] highlightRenderers;

        [SerializeField] private Color highlightColor = Color.yellow;

        private MaterialPropertyBlock propertyBlock;

        private static readonly int BaseColorProperty = Shader.PropertyToID("_BaseColor");

        private static readonly int ColorProperty = Shader.PropertyToID("_Color");

        /// <summary>
        /// Gets the maximum distance from which this object can be interacted with.
        /// </summary>
        public float InteractionRange => interactionRange;

        /// <summary>
        /// Gets the text shown when the player hovers this interactable.
        /// </summary>
        public string InteractionName => interactionName;

       protected virtual void Awake()
        {
            propertyBlock = new MaterialPropertyBlock();

        if (highlightRenderers == null || highlightRenderers.Length == 0)
            {
                highlightRenderers = GetComponentsInChildren<Renderer>();
            }
        }

        /// <summary>
        /// Performs this object's interaction behaviour.
        /// </summary>
        public virtual void Interact(GameObject interactingObject)
        {
            Debug.Log($"Interacted with {interactionName}");
        }

        /// <summary>
        /// Determines whether a position is within interaction range.
        /// </summary>
        /// <param name="playerPosition">
        /// The player's current world position.
        /// </param>
        /// <returns>
        /// True when the player is close enough to interact.
        /// </returns>
        public bool IsWithinInteractionRange(Vector3 playerPosition)
        {
            return GetHorizontalDistance(playerPosition) <= interactionRange;
        }

        /// <summary>
        /// Attempts to find the closest reachable NavMesh point near this object.
        /// </summary>
        /// <param name="agent">
        /// The player's NavMeshAgent.
        /// </param>
        /// <param name="playerPosition">
        /// The player's current world position.
        /// </param>
        /// <param name="interactionPoint">
        /// The selected reachable interaction point.
        /// </param>
        /// <returns>
        /// True when a complete path to an interaction point is found.
        /// </returns>
        public bool TryGetInteractionPoint(
            NavMeshAgent agent,
            Vector3 playerPosition,
            out Vector3 interactionPoint)
        {
            interactionPoint = playerPosition;

            if (agent == null || !agent.isOnNavMesh)
            {
                return false;
            }

            Vector3 objectPosition = transform.position;

            // Position candidate points slightly inside the interaction range
            // so the player does not stop just outside the usable distance.
            float approachRadius = Mathf.Max(
                0.25f,
                interactionRange * 0.75f);

            float shortestPathLength = Mathf.Infinity;
            bool foundPoint = false;

            for (int i = 0; i < sampleCount; i++)
            {
                float angle = i * Mathf.PI * 2f / sampleCount;

                Vector3 direction = new Vector3(
                    Mathf.Cos(angle),
                    0f,
                    Mathf.Sin(angle));

                Vector3 testPosition =
                    objectPosition + direction * approachRadius;

                if (!NavMesh.SamplePosition(
                        testPosition,
                        out NavMeshHit navHit,
                        navMeshSampleDistance,
                        NavMesh.AllAreas))
                {
                    continue;
                }

                NavMeshPath path = new NavMeshPath();

                if (!agent.CalculatePath(navHit.position, path))
                {
                    continue;
                }

                if (path.status != NavMeshPathStatus.PathComplete)
                {
                    continue;
                }

                float pathLength = CalculatePathLength(path);

                if (pathLength < shortestPathLength)
                {
                    shortestPathLength = pathLength;
                    interactionPoint = navHit.position;
                    foundPoint = true;
                }
            }

            return foundPoint;
        }

        private float GetHorizontalDistance(Vector3 position)
        {
            Vector3 objectPosition = transform.position;

            objectPosition.y = 0f;
            position.y = 0f;

            return Vector3.Distance(position, objectPosition);
        }

        private float CalculatePathLength(NavMeshPath path)
        {
            if (path.corners.Length < 2)
            {
                return 0f;
            }

            float totalLength = 0f;

            for (int i = 1; i < path.corners.Length; i++)
            {
                totalLength += Vector3.Distance(
                    path.corners[i - 1],
                    path.corners[i]);
            }

            return totalLength;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.DrawWireSphere(
                transform.position,
                interactionRange);
        }

        
    /// <summary>
    /// Eanbles or diables objects visual highlight
    /// </summary>
    /// <param name="isHighlighted">
    /// true to display highlight; false restore normal apperence;
    /// </param>
        public void SetHighlighted(bool isHighlighted)
        {
            if (highlightRenderers == null)
            {
                return;
            }

            foreach (Renderer targetRenderer in highlightRenderers)
            {
                if(targetRenderer == null)
                {
                    continue;
                }

                ApplyHighlight(targetRenderer, isHighlighted);
                
            }
        }

        private void ApplyHighlight(
            Renderer targetRenderer,
            bool isHighlighted)
        {
            Material shaderMaterial = targetRenderer.sharedMaterial;

            if(shaderMaterial == null)
            {
                return;
            }

            targetRenderer.GetPropertyBlock(propertyBlock);


            if(isHighlighted)
            {
                SetRendererColor(
                    shaderMaterial,
                    propertyBlock,
                    highlightColor);
            }
            else
            {
                propertyBlock.Clear();
            }

            targetRenderer.SetPropertyBlock(propertyBlock);
        }

        private void SetRendererColor(
            Material material, 
            MaterialPropertyBlock block,
            Color color)
        {
            if(material.HasProperty(BaseColorProperty))
            {
                block.SetColor(BaseColorProperty, color);
                return;
            }

            if(material.HasProperty(ColorProperty))
            {
                block.SetColor(ColorProperty, color);
            }
        }
    }
}