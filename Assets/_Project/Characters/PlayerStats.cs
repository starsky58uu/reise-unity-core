using Reise.Core;
using UnityEngine;

namespace Reise.Characters
{
    /// <summary>
    /// Runtime player stats. Filled once by point buy; never stored on a ScriptableObject.
    /// </summary>
    public sealed class PlayerStats : MonoBehaviour
    {
        StatBlock block;
        bool confirmed;

        public bool HasConfirmed => confirmed;

        public StatBlock Block => block;

        public int Get(StatType stat) => confirmed ? block.Get(stat) : 0;

        void OnEnable()
        {
            GameEvents.PointBuyConfirmed += HandleConfirmed;
        }

        void OnDisable()
        {
            GameEvents.PointBuyConfirmed -= HandleConfirmed;
        }

        void HandleConfirmed(StatBlock stats)
        {
            block = stats;
            confirmed = true;
        }
    }
}
