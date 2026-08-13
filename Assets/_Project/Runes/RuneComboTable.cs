using System;
using System.Collections.Generic;

namespace Reise.Runes
{
    /// <summary>
    /// Maps sorted 3-from-5 rune element ids (0..4) to StoneResult.
    /// Matches docs/shared-names.md + gameplay outline.
    /// </summary>
    public static class RuneComboTable
    {
        static readonly Dictionary<int, Core.StoneResult> ByKey = new()
        {
            { Key(0, 1, 2), Core.StoneResult.Eternity },
            { Key(0, 1, 3), Core.StoneResult.Madness },
            { Key(0, 1, 4), Core.StoneResult.Calamity },
            { Key(0, 2, 3), Core.StoneResult.Ruin },
            { Key(0, 2, 4), Core.StoneResult.Martyrdom },
            { Key(0, 3, 4), Core.StoneResult.Obsession },
            { Key(1, 2, 3), Core.StoneResult.Bliss },
            { Key(1, 2, 4), Core.StoneResult.Downfall },
            { Key(1, 3, 4), Core.StoneResult.Mercy },
            { Key(2, 3, 4), Core.StoneResult.Redemption },
        };

        public static Core.StoneResult Resolve(int a, int b, int c)
        {
            var values = new[] { a, b, c };
            Array.Sort(values);
            if (!ByKey.TryGetValue(Key(values[0], values[1], values[2]), out var result))
            {
                throw new ArgumentException($"No StoneResult for combo ({a},{b},{c}).");
            }

            return result;
        }

        public static Core.StoneResult Resolve(Core.RuneElement a, Core.RuneElement b, Core.RuneElement c) =>
            Resolve((int)a, (int)b, (int)c);

        static int Key(int a, int b, int c) => (a * 25) + (b * 5) + c;
    }
}
