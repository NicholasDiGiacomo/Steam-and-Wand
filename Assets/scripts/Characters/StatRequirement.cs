using System;
using UnityEngine;

namespace SteamAndWand.Characters
{

    /// <summary>
    /// Describes a stat requirement that must be met by a character.
    /// </summary>
    [Serializable]
    public class StatRequirement 
    {
        [SerializeField]
        private CharacterStatType statType;

        [SerializeField]
        [Min(0)]
        private int minimumValue = 1;

        public CharacterStatType StatType => statType;

        public int MinumumValue => minimumValue;


        public bool IsMetBy(CharacterStats characterStats)
        {
            if(characterStats == null)
            {
                return false;
            }

            return characterStats.GetStat(statType) >= minimumValue;
        }

        public string GetDisplayText()
        {
            return $"[{statType} {minimumValue}]";
        }
        
    }
}


