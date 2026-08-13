namespace Reise.Narrative
{
    /// <summary>The player's running position on the star chart.</summary>
    public sealed class AlignmentTrack
    {
        public AlignmentVector Current { get; private set; } = AlignmentVector.Origin;

        public AlignmentQuadrant Quadrant => Current.Quadrant;

        public AlignmentVector Apply(AlignmentVector delta)
        {
            Current += delta;
            return Current;
        }

        public void Reset()
        {
            Current = AlignmentVector.Origin;
        }
    }
}