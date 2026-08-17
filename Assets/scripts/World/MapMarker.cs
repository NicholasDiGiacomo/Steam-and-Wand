using UnityEngine;


namespace SteamAndWand.World
{
    /// <summary>
    /// Marks a world object as something that can appear on the local map.
    /// </summary>
    public class MapMarker : MonoBehaviour
    {
        [SerializeField] 
        private string markerName = "Map Marker";

        [SerializeField]
        private bool discovered = true;

        public string MarkerName => markerName;
        public bool Discovered => discovered;

        public Vector3 WorldPosition => transform.position;
    }
}



