using AssetComponents.Editor;
using AssetComponents.Models;
using UnityEngine;

namespace AssetComponents.Components.Notes
{
    public class AddVanillaArrows : MonoBehaviour
    {
        [OptionalProperty]
        [Tooltip("Where to move the arrows to")]
        public Transform arrowParent;
        
        [Space]
        [Tooltip("Which color from a color scheme should be given")]
        public ColorSchemeType colorSchemeType;

        [Space]
        [Tooltip("Whether the arrows should always use the specified color")]
        public bool useOwnColor;
        public Color color = Color.white;
    }
}