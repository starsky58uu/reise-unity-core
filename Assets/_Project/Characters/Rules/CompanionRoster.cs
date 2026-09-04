using Reise.Core;

namespace Reise.Characters
{
    /// <summary>
    /// Canonical companion table from the designer sheet. Every row totals 20.
    /// </summary>
    public static class CompanionRoster
    {
        public static readonly CompanionInfo[] All =
        {
            Entry("reia", "蕾雅", "觀星者", 2, 3, 3, 7, 5, true),
            Entry("astrope", "阿斯特羅佩", "惡魔", 3, 4, 6, 3, 4, true),
            Entry("valeria", "瓦萊麗亞", "蠻族", 7, 6, 4, 2, 1, true),
            Entry("daphne", "達芙妮", "花精", 1, 2, 4, 6, 7, true),
            Entry("hephaestus", "海菲斯特", "矮人", 6, 7, 3, 1, 3, true),
            Entry("claire", "克萊兒", "人類", 1, 1, 3, 7, 8, false),
            Entry("ferrier", "斐利埃", "精靈", 2, 2, 6, 3, 7, false),
            Entry("vianceir", "維安賽希爾", "墮天使", 2, 3, 3, 6, 6, false),
            Entry("lan", "藍", "魚人", 2, 2, 2, 6, 8, false),
            Entry("ignis", "伊格尼斯", "龍人", 8, 6, 3, 1, 2, false),
        };

        public static bool TryGet(string characterId, out CompanionInfo info)
        {
            for (var i = 0; i < All.Length; i++)
            {
                if (All[i].CharacterId == characterId)
                {
                    info = All[i];
                    return true;
                }
            }

            info = default;
            return false;
        }

        public static bool IsAvailableAtStart(string characterId)
        {
            return TryGet(characterId, out var info) && info.AvailableAtStart;
        }

        static CompanionInfo Entry(
            string id,
            string displayName,
            string race,
            int attack,
            int stamina,
            int agility,
            int wisdom,
            int intelligence,
            bool availableAtStart)
        {
            return new CompanionInfo(
                id,
                displayName,
                race,
                new StatBlock(attack, stamina, agility, wisdom, intelligence),
                availableAtStart);
        }
    }
}
