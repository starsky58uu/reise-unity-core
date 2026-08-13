using System.Collections.Generic;

namespace Reise.Trials
{
    /// <summary>
    /// Bone tray (waiting) -> silver tray (in play) -> gold tray (completed).
    /// A coin arriving at a full silver tray ends the run.
    /// </summary>
    public sealed class CoinTrays
    {
        /// <summary>Demo: the third coin arriving ends the run. Full game uses 3.</summary>
        public const int DemoSilverCapacity = 2;

        readonly Queue<string> bone = new Queue<string>();
        readonly List<string> silver = new List<string>();
        readonly List<string> gold = new List<string>();

        public CoinTrays(IEnumerable<string> coinIds, int silverCapacity = DemoSilverCapacity)
        {
            foreach (string coinId in coinIds)
            {
                bone.Enqueue(coinId);
            }

            SilverCapacity = silverCapacity;
        }

        public int SilverCapacity { get; }

        public int BoneCount => bone.Count;

        public IReadOnlyList<string> Silver => silver;

        public IReadOnlyList<string> Gold => gold;

        public bool IsOverflowed { get; private set; }

        /// <summary>
        /// Moves the next waiting coin into play.
        /// Returns the coin id, or null when no coin entered play.
        /// </summary>
        public string ReleaseNextCoin()
        {
            if (IsOverflowed || bone.Count == 0)
            {
                return null;
            }

            if (silver.Count >= SilverCapacity)
            {
                IsOverflowed = true;
                return null;
            }

            string coinId = bone.Dequeue();
            silver.Add(coinId);
            return coinId;
        }

        /// <summary>Moves a coin from the silver tray to the gold tray.</summary>
        public bool CompleteTrial(string coinId)
        {
            if (!silver.Remove(coinId))
            {
                return false;
            }

            gold.Add(coinId);
            return true;
        }
    }
}