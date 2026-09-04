using Reise.Core;

namespace Reise.Characters
{
    /// <summary>Authored companion row. Values also live on Character_*.asset.</summary>
    public readonly struct CompanionInfo
    {
        public readonly string CharacterId;
        public readonly string DisplayName;
        public readonly string Race;
        public readonly StatBlock Stats;
        public readonly bool AvailableAtStart;

        public CompanionInfo(
            string characterId,
            string displayName,
            string race,
            StatBlock stats,
            bool availableAtStart)
        {
            CharacterId = characterId;
            DisplayName = displayName;
            Race = race;
            Stats = stats;
            AvailableAtStart = availableAtStart;
        }

        public int TotalPoints =>
            Stats.Get(StatType.Attack) +
            Stats.Get(StatType.Stamina) +
            Stats.Get(StatType.Agility) +
            Stats.Get(StatType.Wisdom) +
            Stats.Get(StatType.Intelligence);
    }
}
