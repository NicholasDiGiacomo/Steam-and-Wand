using System.Collections.Generic;
using UnityEngine;
using SteamAndWand.World;
using TMPro;
using UnityEngine.InputSystem;

namespace SteamAndWand.UI
{
    /// <summary>
    /// Displays a simple local map using world positions converted into UI positions.
    /// </summary>
    public class LocalMapUI : MonoBehaviour
    {

        [Header("Map Orientation")]
        [SerializeField]
        private bool alignMapToScreen = true;

        [SerializeField]
        private Transform mapOrientationReference;

        [SerializeField]
        private bool invertMapX;

        [SerializeField]
        private bool invertMapY;

        [Header("World References")]
        [SerializeField]
        private Transform playerTransform;

        [SerializeField]
        private bool findMarkersOnEnable = true;

        [SerializeField]
        private MapMarker[] mapMarkers;

        [Header("Marker Lables")]
        [SerializeField]
        private bool showMarkerLables = true;

        [Header("Map Area")]
        [SerializeField]
        private RectTransform mapArea;

        [SerializeField]
        private RectTransform markerContainer;

        [SerializeField]
        private RectTransform playerMarker;

        [SerializeField]
        private RectTransform markerPrefab;

        [Header("World Bounds")]
        [SerializeField]
        private Vector2 worldCenter = Vector2.zero;

        [SerializeField]
        private Vector2 worldSize = new Vector2(40f, 40f);

        [Header("Pan and Zoom")]
        [SerializeField]
        private RectTransform mapContent;

        [SerializeField]
        private float zoom = 1f;

        [SerializeField]
        private float minZoom = 0.75f;

        [SerializeField]
        private float maxZoom = 2.5f;

        [SerializeField]
        private float zoomSpeed = 0.1f;

        [SerializeField]
        private float  panSpeed = 1f;

        private bool isPanning; 
        private Vector2 lastMousePosition;

        private readonly List<RectTransform> createdMarkers =
            new List<RectTransform>();

        private void OnEnable()
        {
            RefreshMap();
        }

        private void Update()
        {
            UpdatePlayerMarker();
            HandleMapInput();
        }

        /// <summary>
        /// Rebuilds the map markers.
        /// </summary>
        public void RefreshMap()
        {
            ClearCreatedMarkers();

            if (findMarkersOnEnable)
            {
                mapMarkers =
                    FindObjectsByType<MapMarker>(
                        FindObjectsSortMode.None);
            }

            CreateWorldMarkers();
            UpdatePlayerMarker();
        }

        private void CreateWorldMarkers()
        {
            if (mapArea == null ||
                markerContainer == null ||
                markerPrefab == null ||
                mapMarkers == null)
            {
                return;
            }

            foreach (MapMarker marker in mapMarkers)
            {
                if (marker == null || !marker.Discovered)
                {
                    continue;
                }

                RectTransform markerIcon =
                    Instantiate(
                        markerPrefab,
                        markerContainer);

                markerIcon.anchoredPosition =
                    WorldToMapPosition(marker.WorldPosition);

                markerIcon.gameObject.name =
                    $"Map Marker - {marker.MarkerName}";


                TMP_Text lableText =
                    markerIcon.GetComponentInChildren<TMP_Text>();

                if(lableText != null)
                {
                    lableText.text = marker.MarkerName;
                    lableText.gameObject.SetActive(showMarkerLables);
                }

                createdMarkers.Add(markerIcon);
            }
        }

        private void UpdatePlayerMarker()
        {
            if (playerTransform == null ||
                playerMarker == null)
            {
                return;
            }

            playerMarker.anchoredPosition =
                WorldToMapPosition(playerTransform.position);
        }

        private Vector2 WorldToMapPosition(Vector3 worldPosition)
{
    if (mapArea == null)
    {
        return Vector2.zero;
    }

    Vector3 centerPosition =
        new Vector3(
            worldCenter.x,
            worldPosition.y,
            worldCenter.y);

    Vector3 offsetFromCenter =
        worldPosition - centerPosition;

    float mapWorldX;
    float mapWorldY;

    if (alignMapToScreen && mapOrientationReference != null)
    {
        Vector3 mapRight =
            Vector3.ProjectOnPlane(
                mapOrientationReference.right,
                Vector3.up);

        Vector3 mapUp =
            Vector3.ProjectOnPlane(
                mapOrientationReference.up,
                Vector3.up);

        if (mapRight.sqrMagnitude <= 0.001f)
        {
            mapRight = Vector3.right;
        }
        else
        {
            mapRight.Normalize();
        }

        if (mapUp.sqrMagnitude <= 0.001f)
        {
            mapUp = Vector3.forward;
        }
        else
        {
            mapUp.Normalize();
        }

        mapWorldX =
            Vector3.Dot(offsetFromCenter, mapRight);

        mapWorldY =
            Vector3.Dot(offsetFromCenter, mapUp);
    }
    else
    {
        mapWorldX = offsetFromCenter.x;
        mapWorldY = offsetFromCenter.z;
    }

    if (invertMapX)
    {
        mapWorldX *= -1f;
    }

    if (invertMapY)
    {
        mapWorldY *= -1f;
    }

    float normalizedX =
        Mathf.InverseLerp(
            -worldSize.x * 0.5f,
            worldSize.x * 0.5f,
            mapWorldX);

    float normalizedY =
        Mathf.InverseLerp(
            -worldSize.y * 0.5f,
            worldSize.y * 0.5f,
            mapWorldY);

    float mapX =
        (normalizedX - 0.5f) * mapArea.rect.width;

    float mapY =
        (normalizedY - 0.5f) * mapArea.rect.height;

    return new Vector2(mapX, mapY);
}

        private void ClearCreatedMarkers()
        {
            foreach (RectTransform marker in createdMarkers)
            {
                if (marker != null)
                {
                    Destroy(marker.gameObject);
                }
            }

            createdMarkers.Clear();
        }

        private void  HandleMapInput()
        {
            if (Mouse.current == null ||
        mapArea == null ||
        mapContent == null)
    {
        return;
    }

            Vector2 mousePosition = 
            Mouse.current.position.ReadValue();

            bool mouseOverMap =
            RectTransformUtility.RectangleContainsScreenPoint(
                mapArea,
                mousePosition);

            if(!mouseOverMap)
            {
                isPanning = false;
                return;
            }

            Vector2 scroll =
            Mouse.current.scroll.ReadValue();

            if(Mathf.Abs(scroll.y) > 0.01f)
            {
                float zoomChange =
                scroll.y * zoomSpeed * 0.01f;

                SetZoom(zoom + zoomChange);
            }
            if(Mouse.current.rightButton.wasPressedThisFrame ||
                Mouse.current.middleButton.wasPressedThisFrame)
            {
                isPanning = true;
                lastMousePosition = mousePosition;


            }
            if(Mouse.current.rightButton.wasReleasedThisFrame ||
                Mouse.current.middleButton.wasReleasedThisFrame)
            {
                isPanning = false;
            }

            if(!isPanning)
            {
                return;
            }

            Vector2 mouseDelta =
            mousePosition - lastMousePosition;

            mapContent.anchoredPosition +=
            mouseDelta * panSpeed;

            lastMousePosition = mousePosition;
        }

        private void SetZoom(float newZoom)
        {
            zoom =
                Mathf.Clamp(
                    newZoom,
                    minZoom,
                    maxZoom);

                    mapContent.localScale =
                    Vector3.one * zoom;
        }

        public void ResetView()
{
    if (mapContent == null)
    {
        return;
    }

    mapContent.anchoredPosition = Vector2.zero;
    SetZoom(1f);
}
    }
}