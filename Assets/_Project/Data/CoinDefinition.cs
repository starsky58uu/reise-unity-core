using UnityEngine;

namespace Reise.Data
{
    [CreateAssetMenu(fileName = "Coin_", menuName = "Reise/Coin Definition")]
    public class CoinDefinition : ScriptableObject
    {
        public string coinId;
        public string displayName;
        public Color iconColor = Color.white;
        public string theme;
    }
}
