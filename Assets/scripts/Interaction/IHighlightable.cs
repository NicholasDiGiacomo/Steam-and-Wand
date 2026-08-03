using UnityEngine;
namespace SteamAndWand
{
    /// <summary>
    /// defines an object that can display a visable highlight
    /// </summary>
    public interface IHighlightable
    {
        /// <summary>
        /// enables or diables an objects highlight
        /// </summary>
        /// <param name="isHighlighted">
        /// true to show highlight; false restore the original appearince; 
        /// </param>
       void SetHighlighted(bool isHighlighted) ;
    }
}

