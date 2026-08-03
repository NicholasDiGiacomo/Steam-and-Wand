using System;
using System.Data.Common;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using SteamAndWand.Interaction;
using UnityEngine.EventSystems;

namespace SteamAndWand.Player
{
    [RequireComponent(typeof(PlayerMovement))]
[RequireComponent(typeof(PlayerInteraction))]

public class PlayerClickController : MonoBehaviour
{
   [Header("Refrence")]
   [SerializeField] private Camera gameplayCamera;
   [SerializeField] private PlayerMovement movement;
   [SerializeField] private PlayerInteraction interaction;

   [Header("Raycast")]
   [SerializeField] private LayerMask clickableLayers = ~0;
   [SerializeField] private float maximumRayDistance = 500f;
   [SerializeField] private float navmeshSampleDistance = 2f;

    private IHighlightable currentHighlight;

    void Awake()
    {
        if(gameplayCamera == null)
        {
            gameplayCamera = Camera.main;
        }

        if(movement == null)
        {
            movement = GetComponent<PlayerMovement>();
        }

        if(interaction == null)
        {
            interaction = GetComponent<PlayerInteraction>();
        }
    }



    private void Update()
{
    if (Mouse.current == null)
    {
        ClearCurrentHighlight();
        return;
    }

    Vector2 mousePosition =
        Mouse.current.position.ReadValue();

    bool pointerIsOverUi =
        EventSystem.current != null &&
        EventSystem.current.IsPointerOverGameObject();

    if (pointerIsOverUi)
    {
        ClearCurrentHighlight();
    }
    else
    {
        UpdateHoverHighlight(mousePosition);
    }

    if (Mouse.current.leftButton.wasPressedThisFrame &&
        !pointerIsOverUi)
    {
        HandleClick(mousePosition);
    }
}
/// <summary>
/// 
/// </summary>
/// <param name="screenPosition"></param>
    private void HandleClick(Vector2 screenPosition)
    {
        if(gameplayCamera == null)
        {
            Debug.LogWarning("no gameplay camera has been assinged");
            return;
        }

        Ray ray = gameplayCamera.ScreenPointToRay(screenPosition);

        if(!Physics.Raycast(ray,
        out RaycastHit hit,
        maximumRayDistance,
        clickableLayers))
        {
            return;
        }

        IInteractable clickedInteractable =
        hit.collider.GetComponentInParent<IInteractable>();

        if(clickedInteractable != null)
        {
            interaction.BeginInteraction(clickedInteractable);
            return;
        }

        interaction.CancelInteraction();
        
        if(NavMesh.SamplePosition(hit.point,
        out NavMeshHit navHit,
        navmeshSampleDistance,
        NavMesh.AllAreas))
        {
            movement.MoveTo(navHit.position);
        }

    }

    private void UpdateHoverHighlight(Vector2 screenPosition)
{
    IHighlightable newHighlight =
        FindHighlightableUnderCursor(screenPosition);

    if (ReferenceEquals(newHighlight, currentHighlight))
    {
        return;
    }

    ClearCurrentHighlight();

    currentHighlight = newHighlight;

    if (currentHighlight != null)
    {
        currentHighlight.SetHighlighted(true);
    }
}

private IHighlightable FindHighlightableUnderCursor(
    Vector2 screenPosition)
{
    if (gameplayCamera == null)
    {
        return null;
    }

    Ray ray =
        gameplayCamera.ScreenPointToRay(screenPosition);

    if (!Physics.Raycast(
            ray,
            out RaycastHit hit,
            maximumRayDistance,
            clickableLayers))
    {
        return null;
    }

    return hit.collider.GetComponentInParent<IHighlightable>();
}

private void ClearCurrentHighlight()
{
    if (currentHighlight == null)
    {
        return;
    }

    currentHighlight.SetHighlighted(false);
    currentHighlight = null;
}

private void OnDisable()
{
    ClearCurrentHighlight();
}
}
}


