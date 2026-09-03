namespace Reise.Core
{
    /// <summary>Snapshot of the five stats. Runtime only — not stored on a ScriptableObject.</summary>
    public readonly struct StatBlock
    {
        public readonly int Attack;
        public readonly int Stamina;
        public readonly int Agility;
        public readonly int Wisdom;
        public readonly int Intelligence;

        public StatBlock(int attack, int stamina, int agility, int wisdom, int intelligence)
        {
            Attack = attack;
            Stamina = stamina;
            Agility = agility;
            Wisdom = wisdom;
            Intelligence = intelligence;
        }

        public int Get(StatType stat)
        {
            switch (stat)
            {
                case StatType.Attack:
                    return Attack;
                case StatType.Stamina:
                    return Stamina;
                case StatType.Agility:
                    return Agility;
                case StatType.Wisdom:
                    return Wisdom;
                case StatType.Intelligence:
                    return Intelligence;
                default:
                    return 0;
            }
        }
    }
}
