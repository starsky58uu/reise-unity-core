using System.Collections.Generic;
using System.Linq;
using Reise.Core;

namespace Reise.Characters
{
    /// <summary>
    /// Turns a raw affinity value into a level. Thresholds are data, not code.
    /// </summary>
    public sealed class AffinityLadder
    {
        public const int MinValue = -100;
        public const int MaxValue = 100;

        readonly AffinityBand[] bands;

        public AffinityLadder(IEnumerable<AffinityBand> rungs)
        {
            bands = rungs.OrderByDescending(band => band.MinValue).ToArray();
        }

        /// <summary>The band table from the design doc.</summary>
        public static AffinityLadder Default()
        {
            return new AffinityLadder(new[]
            {
                new AffinityBand(AffinityLevel.Hostile, MinValue),
                new AffinityBand(AffinityLevel.Stranger, 0),
                new AffinityBand(AffinityLevel.Acquaintance, 20),
                new AffinityBand(AffinityLevel.Neutral, 40),
                new AffinityBand(AffinityLevel.Familiar, 60),
                new AffinityBand(AffinityLevel.Close, 80),
                new AffinityBand(AffinityLevel.Devotion, 100),
            });
        }

        public static int Clamp(int value)
        {
            if (value < MinValue)
            {
                return MinValue;
            }

            return value > MaxValue ? MaxValue : value;
        }

        public AffinityLevel LevelFor(int value)
        {
            int clamped = Clamp(value);

            foreach (AffinityBand band in bands)
            {
                if (clamped >= band.MinValue)
                {
                    return band.Level;
                }
            }

            return AffinityLevel.Hostile;
        }
    }
}