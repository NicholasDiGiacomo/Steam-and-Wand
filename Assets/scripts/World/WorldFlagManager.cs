using System.Collections.Generic;
using UnityEngine;


namespace SteamAndWand.World
{
    /// <summary>
    /// Tracks persistent world events and dialogue flags.
    /// </summary>
    public class WorldFlagManager : MonoBehaviour
    {
      private readonly HashSet<string> flags = new();

        /// <summary>
        /// Checks whether a world flag has been set.
        /// </summary> 

        public bool HasFlag(string flagId)
        {
            return !string.IsNullOrWhiteSpace(flagId)
                && flags.Contains(flagId);

        }

        /// <summary>
        /// Records a world event or decision.
        /// </summary>
        public void SetFlag(string flagId)
        {
            if (!string.IsNullOrWhiteSpace(flagId))
            {
                flags.Add(flagId);
            }
        }

        /// <summary>
        /// Captures world flags for saving.
        /// </summary>
        public List<string> CaptureFlags()
        {
            return new List<string>(flags);
        }

        /// <summary>
        /// Restores previously saved world flags.
        /// </summary>
        public void RestoreFlags(List<string> savedFlags)
        {
            flags.Clear();

            if (savedFlags == null)
            {
                return;
            }

            foreach (string flag in savedFlags)
            {
                SetFlag(flag);
            }


        }
    }
}

