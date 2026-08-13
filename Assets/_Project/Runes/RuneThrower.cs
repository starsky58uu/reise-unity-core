using System;
using System.Collections.Generic;
using Reise.Core;

namespace Reise.Runes
{
    /// <summary>
    /// Scheme C: each throw is independent (5 pick 3). Return unique results only.
    /// </summary>
    public sealed class RuneThrower
    {
        readonly Random random;

        public RuneThrower(int? seed = null)
        {
            random = seed.HasValue ? new Random(seed.Value) : new Random();
        }

        public IReadOnlyList<StoneResult> ThrowUnique(int throwCount)
        {
            if (throwCount < 1)
            {
                throwCount = 1;
            }

            var unique = new List<StoneResult>();
            var seen = new HashSet<StoneResult>();

            for (var i = 0; i < throwCount; i++)
            {
                var result = DrawOnce();
                if (seen.Add(result))
                {
                    unique.Add(result);
                }
            }

            return unique;
        }

        public StoneResult DrawOnce()
        {
            var pick = PickThreeDistinct();
            return RuneComboTable.Resolve(pick[0], pick[1], pick[2]);
        }

        int[] PickThreeDistinct()
        {
            var pool = new List<int> { 0, 1, 2, 3, 4 };
            var picked = new int[3];
            for (var i = 0; i < 3; i++)
            {
                var index = random.Next(pool.Count);
                picked[i] = pool[index];
                pool.RemoveAt(index);
            }

            return picked;
        }
    }
}
