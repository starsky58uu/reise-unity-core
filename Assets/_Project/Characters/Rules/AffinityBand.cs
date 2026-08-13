using Reise.Core;

namespace Reise.Characters
{
    /// <summary>One rung of the affinity ladder: this level starts at this value.</summary>
    public readonly struct AffinityBand
    {
        public AffinityBand(AffinityLevel level, int minValue)
        {
            Level = level;
            MinValue = minValue;
        }

        public AffinityLevel Level { get; }

        public int MinValue { get; }
    }
}