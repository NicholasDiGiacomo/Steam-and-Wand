using System;
using UnityEngine;

namespace SteamAndWand.Characters
{

    /// <summary>
    /// Stores the value of one character stat.
    /// </summary>
    [Serializable]
    public class CharacterStatValue
    {
       [SerializeField] 
       private CharacterStatType statType;


        
       [SerializeField]
       [Min(0)]
       private int value = 5;
        /// <summary>
        /// Gets the stat represented by this value.
        /// </summary>
       public CharacterStatType StatType => statType;
        /// <summary>
        /// Gets the current value of this stat.
        /// </summary>
       public int Value=> value;

       public CharacterStatValue(
        CharacterStatType statType,
        int value
       )
        {
            this.statType = statType;
            this.value = Mathf.Max(0, value);
        }
        /// <summary>
        /// Sets this stat to a new value.
        /// </summary>
        public void SetValue(int newValue)
        {
            value = Mathf.Max(0, value);
        }
    }

}

 
