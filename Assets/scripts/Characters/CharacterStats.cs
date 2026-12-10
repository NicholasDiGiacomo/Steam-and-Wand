using System;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

namespace SteamAndWand.Characters
{
    /// <summary>
    /// Stores and exposes character stats for gameplay checks.
    /// </summary>
    [DisallowMultipleComponent]
    public class CharacterStats : MonoBehaviour
    {
        private const int DefaultStatValue = 5;

        [SerializeField]
        private List<CharacterStatValue> stats =
        new List<CharacterStatValue>();
        /// <summary>
        /// Raised whenever one or more stats change.
        /// </summary>
        public event Action StatsChanged;
        /// <summary>
        /// Gets all stat values.
        /// </summary>
        public IReadOnlyList<CharacterStatValue> Stats => stats;

        void Reset()
        {
           EnsureAllStatsExist(); 
        }

        void Awake()
        {
            EnsureAllStatsExist();
        }

        void OnValidate()
        {
           EnsureAllStatsExist();
            ValidateDuplicateStats(); 
        }
        /// <summary>
        /// Gets the current value of a stat.
        /// </summary>
        public int GetStat(CharacterStatType statType)
        {
            CharacterStatValue stat =
            FindStat(statType);

            if(stat == null)
            {
                return 0;
            }

            return stat.Value;
        }
        /// <summary>
        /// Sets a stat to a new value.
        /// </summary>
        public void SetStat(
            CharacterStatType statType,
            int value)
        {
            int safeValue = 
            Mathf.Max(0, value);

            CharacterStatValue stat =
            FindStat(statType);

            if(stat == null)
            {
                stats.Add(
                    new CharacterStatValue(statType,
                    safeValue));

                    NotifyStatsChanged();
                    return;
            }

            if(stat.Value == safeValue)
            {
                return;
            }

            stat.SetValue(safeValue);
            NotifyStatsChanged();
        }
        /// <summary>
        /// Checks whether this character meets a stat requirement.
        /// </summary>
        public bool MeetsRequirement(
            StatRequirement requirement
        )
        {
           if(requirement == null)
            {
                return true;
            }

            return requirement.IsMetBy(this);
        }
        /// <summary>
        /// Checks whether this character has at least the requested stat value.
        /// </summary>
        public bool MeetsRequirement(
            CharacterStatType statType,
            int minimumValue
        )
        {
            return GetStat(statType) >= minimumValue;
        }

        private CharacterStatValue FindStat(
            CharacterStatType statType
        )
        {
            if (stats == null)
            {
                return null;
            }

            foreach (CharacterStatValue stat in stats)
            {
                if (stat == null)
                {
                    continue;
                }

                if (stat.StatType == statType)
                {
                    return stat;
                }
            }

            return null;
        }

        private void EnsureAllStatsExist()
        {
            if (stats == null)
            {
                stats = new List<CharacterStatValue>();
            }

            foreach (CharacterStatType statType in
                     Enum.GetValues(typeof(CharacterStatType)))
            {
                if (FindStat(statType) != null)
                {
                    continue;
                }

                stats.Add(
                    new CharacterStatValue(
                        statType,
                        DefaultStatValue));
            }
        }

        private void ValidateDuplicateStats()
        {
            if (stats == null)
            {
                return;
            }

            HashSet<CharacterStatType> seenStats =
                new HashSet<CharacterStatType>();

            foreach (CharacterStatValue stat in stats)
            {
                if (stat == null)
                {
                    continue;
                }

                if (!seenStats.Add(stat.StatType))
                {
                    Debug.LogWarning(
                        $"{name} has duplicate entries for stat '{stat.StatType}'.",
                        this);
                }
            } 
        }
        private void NotifyStatsChanged()
        {
            StatsChanged?.Invoke();
        }
    }
}


