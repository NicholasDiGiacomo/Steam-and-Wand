using UnityEngine;
using UnityEngine.AI;

namespace SteamAndWand.Items
{
    [CreateAssetMenu(
        fileName = "New Item",
        menuName = "Steam and Wand/Items/Item Definition"
    )]
    public class ItemDefinition : ScriptableObject
    {
        [Header("Identity")]

        [SerializeField] private string itemId;
        [SerializeField] private string displayName;
        

        [Header("Description")]

        [SerializeField][TextArea(2, 5)] private string description;

        [Header("Inventory")]
        [SerializeField] private Sprite icon;
        [SerializeField] private bool stackable = true;
        [SerializeField] [Min(1)] private int maxStackSize = 99; 

        [Header("Economy")]
        [SerializeField] private float weight = 0f;
        [SerializeField] private int value = 0;
        
        public string ItemId => itemId;
        public string DisplayName => displayName;

      
        public string Description => description;
        public Sprite Icon => icon;
        public bool Stackable => stackable;
        public int MaxStackSize => maxStackSize;
        public float Weight => weight;
        public int Value => value;


    }
}

 