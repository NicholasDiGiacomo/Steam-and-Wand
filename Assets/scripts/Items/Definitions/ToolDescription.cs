using UnityEngine;

namespace SteamAndWand.Items
{
    [CreateAssetMenu(
        fileName = "New Tool",
        menuName = "Steam and Wand/Items/Tool")]
    public class ToolDefinition : ItemDefinition
    {
        [Header("Tool")]

        [SerializeField]
        private float toolPower = 1f;

        public float ToolPower => toolPower;
    }
}