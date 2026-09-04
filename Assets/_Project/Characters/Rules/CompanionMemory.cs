namespace Reise.Characters
{
    /// <summary>
    /// Survives scene loads. Companion pick writes here; later slices read it.
    /// </summary>
    public static class CompanionMemory
    {
        public static bool HasPicked { get; private set; }

        public static string CharacterId { get; private set; }

        public static void Remember(string characterId)
        {
            CharacterId = characterId;
            HasPicked = !string.IsNullOrEmpty(characterId);
        }

        public static void Clear()
        {
            CharacterId = null;
            HasPicked = false;
        }
    }
}
