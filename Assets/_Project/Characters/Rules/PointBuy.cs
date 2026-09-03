using Reise.Core;

namespace Reise.Characters
{
    /// <summary>
    /// One-time 20-point spend across the five stats. Floor 0, no per-stat cap in the demo.
    /// </summary>
    public sealed class PointBuy
    {
        public const int Budget = 20;
        public const int MinPerStat = 0;

        readonly int[] values = new int[5];

        public int Spent
        {
            get
            {
                var sum = 0;
                for (var i = 0; i < values.Length; i++)
                {
                    sum += values[i];
                }

                return sum;
            }
        }

        public int Remaining => Budget - Spent;

        public bool CanConfirm => Remaining == 0;

        public int Get(StatType stat) => values[(int)stat];

        public bool TryIncrease(StatType stat)
        {
            if (Remaining <= 0)
            {
                return false;
            }

            values[(int)stat]++;
            return true;
        }

        public bool TryDecrease(StatType stat)
        {
            var index = (int)stat;
            if (values[index] <= MinPerStat)
            {
                return false;
            }

            values[index]--;
            return true;
        }

        public void Reset()
        {
            for (var i = 0; i < values.Length; i++)
            {
                values[i] = 0;
            }
        }

        public StatBlock ToBlock()
        {
            return new StatBlock(
                values[(int)StatType.Attack],
                values[(int)StatType.Stamina],
                values[(int)StatType.Agility],
                values[(int)StatType.Wisdom],
                values[(int)StatType.Intelligence]);
        }
    }
}
