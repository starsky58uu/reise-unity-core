using Reise.Core;

namespace Reise.Characters
{
    /// <summary>One character's current affinity toward the player.</summary>
    public sealed class AffinityTrack
    {
        readonly AffinityLadder ladder;

        public AffinityTrack(string characterId, int startValue, AffinityLadder ladder)
        {
            CharacterId = characterId;
            this.ladder = ladder;
            Value = AffinityLadder.Clamp(startValue);
        }

        public string CharacterId { get; }

        public int Value { get; private set; }

        public AffinityLevel Level => ladder.LevelFor(Value);

        /// <summary>Applies a change and returns the new value.</summary>
        public int Add(int delta)
        {
            Value = AffinityLadder.Clamp(Value + delta);
            return Value;
        }
    }
}