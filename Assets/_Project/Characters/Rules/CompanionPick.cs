namespace Reise.Characters
{
    /// <summary>One-time starting companion choice. Only the five available-at-start ids are legal.</summary>
    public sealed class CompanionPick
    {
        public string SelectedId { get; private set; }

        public bool CanConfirm => !string.IsNullOrEmpty(SelectedId);

        public bool TrySelect(string characterId)
        {
            if (!CompanionRoster.IsAvailableAtStart(characterId))
            {
                return false;
            }

            SelectedId = characterId;
            return true;
        }
    }
}
