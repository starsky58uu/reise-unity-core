using System.Collections.Generic;

namespace Reise.Narrative
{
    /// <summary>
    /// Decides whether the run is over yet. Pure rules: it is told the state, it never asks for it.
    /// </summary>
    public sealed class EndingRules
    {
        public const string Coronation = "coronation";
        public const string Collapse = "collapse";

        readonly string crowningCoinId;

        public EndingRules(string crowningCoinId = "crown")
        {
            this.crowningCoinId = crowningCoinId;
        }

        /// <summary>Returns the ending id, or null while the run continues.</summary>
        public string Evaluate(
            IReadOnlyCollection<string> completedCoinIds,
            AlignmentVector alignment,
            bool silverOverflowed)
        {
            if (silverOverflowed)
            {
                return Collapse;
            }

            if (completedCoinIds == null)
            {
                return null;
            }

            foreach (string coinId in completedCoinIds)
            {
                if (coinId == crowningCoinId && alignment.IsGood)
                {
                    return Coronation;
                }
            }

            return null;
        }
    }
}