using Reise.Core;

namespace Reise.Characters
{
    /// <summary>
    /// Survives scene loads. Point buy writes here; MainGame's PlayerStats reads it.
    /// </summary>
    public static class PlayerStatMemory
    {
        public static bool HasConfirmed { get; private set; }

        public static StatBlock Block { get; private set; }

        public static void Remember(StatBlock block)
        {
            Block = block;
            HasConfirmed = true;
        }

        public static void Clear()
        {
            Block = default;
            HasConfirmed = false;
        }
    }
}
