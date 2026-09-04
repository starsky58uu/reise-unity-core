using Reise.Core;
using UnityEngine;

namespace Reise.Characters
{
    /// <summary>
    /// Runtime player stats. Filled once by point buy; never stored on a ScriptableObject.
    /// Values live in PlayerStatMemory so they survive TitleScreen → CharacterSetup → MainGame.
    /// </summary>
    public sealed class PlayerStats : MonoBehaviour
    {
        public bool HasConfirmed => PlayerStatMemory.HasConfirmed;

        public StatBlock Block => PlayerStatMemory.Block;

        public int Get(StatType stat) => PlayerStatMemory.HasConfirmed ? PlayerStatMemory.Block.Get(stat) : 0;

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
            PlayerStatMemory.Remember(stats);
        }
    }
}
