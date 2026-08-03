using System;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;

namespace SteamAndWand.Player
{
    [RequireComponent(typeof(NavMeshAgent))]

/// <summary>
/// Controls player movement using Unity's NavMeshAgent.
/// Responsible for movement, stopping, and displaying the destination marker.
/// </summary>


public class PlayerMovement : MonoBehaviour
{
    /// <summary>
    /// navmesh agent is responsible for moving the player 
    /// </summary>
    [Header("Refrence")]
   [SerializeField] private NavMeshAgent agent;
/// <summary>
/// clicked indicator prefab refrences clicked indicator game object 
/// </summary>
   [Header("Destination Indicator")]
   [SerializeField] private GameObject clickIndicatorPrefab;
   [SerializeField] float indicatorHight = 0.03f;


   private GameObject currentIndicator;
   public NavMeshAgent Agent => agent;


    void Awake()
    {
        if(agent == null)
        {
            agent = GetComponent<NavMeshAgent>();
        }
    }

    void Update()
    {
        if(currentIndicator != null && 
        currentIndicator.activeSelf &&
        HasReachedDestination())
        {
            HideIndicator();
        }
    }
/// <summary>
/// moves player to requested world position
/// </summary>
/// <param name="destination"></param>
/// <returns>
/// true if navmesh accepts destination
/// </returns>
    public bool MoveTo(Vector3 destination)
    {
        if(agent == null || !agent.isActiveAndEnabled || !agent.isOnNavMesh)
        {
            Debug.LogWarning("the player can't move because its not on NavMesh");
            return false;
        }

        bool destinationAccepted = agent.SetDestination(destination);

        if(destinationAccepted)
        {
            ShowIndicator(destination); 
        }
        return destinationAccepted;
    }
/// <summary>
/// stops current movement 
/// </summary>
/// <param name="hideIndicator"></param>
/// <returns>
/// if true hides movement indicator
/// </returns>
    public void StopMovement(bool hideIndicator = true)
    {
        if(agent != null && agent.isOnNavMesh)
        {
            agent.ResetPath();
        }

        if(hideIndicator)
        {
            HideIndicator();
        }
    }
/// <summary>
/// determins if the player has reached the desired destination
/// </summary>
/// <returns>
/// if true player is no longer moving
/// </returns>
    private bool HasReachedDestination()
    {
        if(agent == null || !agent.isOnNavMesh || agent.pathPending)
        {
            return false;
        }

        float arrivalDistance = agent.stoppingDistance + 0.05f;

        if(agent.remainingDistance > arrivalDistance)
        {
            return false;
        }

        return !agent.hasPath || agent.velocity.sqrMagnitude < 0.01f;
    }
/// <summary>
/// creates a movement indicator at desired destination
/// </summary>
/// <param name="position"></param>
    private void ShowIndicator(Vector3 position)
    {
        if(clickIndicatorPrefab == null)
        {
            return;
        }

        Vector3 indicatorPosition =
        position + Vector3.up * indicatorHight;

        if(currentIndicator == null)
        {
            currentIndicator = Instantiate(
                clickIndicatorPrefab,
                indicatorPosition,
                Quaternion.identity);
        }
        else
        {
            currentIndicator.transform.position = indicatorPosition;
            currentIndicator.SetActive(true);
        }
    }
/// <summary>
/// removes indicator if movement is canceled
/// </summary>
    private void HideIndicator()
    {
        if(currentIndicator != null)
        {
            currentIndicator.SetActive(false);
        }
    }

    
}

}
    


