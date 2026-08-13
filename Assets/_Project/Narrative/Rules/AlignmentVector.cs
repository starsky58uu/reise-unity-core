namespace Reise.Narrative
{
    /// <summary>
    /// A point on the star chart. X: + good / - evil. Y: + order / - chaos.
    /// Kept engine-free on purpose; the Unity layer converts from Vector2.
    /// </summary>
    public readonly struct AlignmentVector
    {
        public static readonly AlignmentVector Origin = new AlignmentVector(0f, 0f);

        public AlignmentVector(float x, float y)
        {
            X = x;
            Y = y;
        }

        public float X { get; }

        public float Y { get; }

        public bool IsGood => X > 0f;

        public bool IsEvil => X < 0f;

        public bool IsOrderly => Y > 0f;

        public bool IsChaotic => Y < 0f;

        /// <summary>Ties (a zero axis) fall on the good / orderly side.</summary>
        public AlignmentQuadrant Quadrant
        {
            get
            {
                if (X == 0f && Y == 0f)
                {
                    return AlignmentQuadrant.Balanced;
                }

                if (X >= 0f)
                {
                    return Y >= 0f ? AlignmentQuadrant.OrderedGood : AlignmentQuadrant.ChaoticGood;
                }

                return Y >= 0f ? AlignmentQuadrant.OrderedEvil : AlignmentQuadrant.ChaoticEvil;
            }
        }

        public static AlignmentVector operator +(AlignmentVector a, AlignmentVector b)
        {
            return new AlignmentVector(a.X + b.X, a.Y + b.Y);
        }

        public override string ToString()
        {
            return $"({X}, {Y}) {Quadrant}";
        }
    }
}