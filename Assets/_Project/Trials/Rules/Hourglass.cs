namespace Reise.Trials
{
    /// <summary>
    /// Counts turns until the next trial coin enters play. One tick per turn.
    /// </summary>
    public sealed class Hourglass //沙漏
    {
        public const int TurnsPerCoin = 5;

        public int TurnsUntilCoin { get; private set; } = TurnsPerCoin; //設私人變數外面才不能亂改

        /// <summary>
        /// Advances one turn. Returns true when a coin should enter play.
        /// </summary>
        public bool Tick()
        {
            TurnsUntilCoin--;

            if (TurnsUntilCoin > 0)
            {
                return false;
            }

            TurnsUntilCoin = TurnsPerCoin;
            return true;
        }
    }
}