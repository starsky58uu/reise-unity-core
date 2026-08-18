using UnityEngine;

namespace Reise.Data
{
    [CreateAssetMenu(fileName = "Coin_", menuName = "Reise/Coin Definition")]
    public class CoinDefinition : ScriptableObject
    {
        public string coinId;
        public string displayName;

        /// <summary>Artwork for the coin face. When set, iconColor is ignored.</summary>
        public Sprite icon;

        /// <summary>Flat tint used while the coin has no artwork yet.</summary>
        public Color iconColor = Color.white;

        public string theme;
    }
}
