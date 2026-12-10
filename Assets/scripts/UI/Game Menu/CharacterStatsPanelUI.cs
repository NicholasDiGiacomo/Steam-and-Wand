using UnityEngine;
using SteamAndWand.Characters;
using TMPro;
using System.Text;

namespace SteamAndWand.UI
{

         /// <summary>
    /// Displays the player's current character stats in the character menu panel.
    /// </summary>
    public class CharacterStatsPanelUI : MonoBehaviour
    {
        [Header("Refrences")]
        [SerializeField]
        private CharacterStats characterStats;

        [SerializeField]
        private TMP_Text statsText;

        void OnEnable()
        {
           if (characterStats != null)
            {
                characterStats.StatsChanged += Refresh;
            }

            Refresh(); 
        }

        void OnDisable()
        {
            if (characterStats != null)
            {
                characterStats.StatsChanged -= Refresh;
            }
        }

        // <summary>
        /// Rebuilds the displayed stat list.
        /// </summary>
        public void Refresh()
        {
            if(statsText == null)
            {
                return;
            }

            if(characterStats == null)
            {
                statsText.text = "no character stats assigned.";
            }

            StringBuilder builder = 
            new StringBuilder();

            foreach (CharacterStatValue stat in characterStats.Stats)
            {
                if(stat == null)
                {
                    continue;
                }
                builder.AppendLine($"{GetDisplayName(stat.StatType)}: {stat.Value}");
            }

            statsText.text = 
            builder.ToString();
        }

        private string GetDisplayName(
            CharacterStatType statType)
        {
            switch(statType)
            {
                case CharacterStatType.Strength:
                return "Strength";

                case CharacterStatType.Dextarity:
                return "Dextarity";

                case CharacterStatType.Endurence:
                return "Endurencr";

                case CharacterStatType.Intelligence:
                return "Intelligence";

                case CharacterStatType.Perception:
                return "Perseption";

                case CharacterStatType.Willpower:
                return "Willpower";

                case CharacterStatType.Charisma:
                return "Charisma";

                case CharacterStatType.Magic:
                return "Magic";

                case CharacterStatType.Technology:
                return "Technology";

                default:
                return statsText.ToString();
            }
        }


    }
}


