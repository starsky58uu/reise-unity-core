using NUnit.Framework;
using Reise.Narrative;

namespace Reise.Narrative.Tests
{
    public class AlignmentTests
    {
        [Test]
        public void Origin_IsBalanced()
        {
            Assert.AreEqual(AlignmentQuadrant.Balanced, AlignmentVector.Origin.Quadrant);
        }

        [Test]
        public void PositiveX_IsGood()
        {
            var mercy = new AlignmentVector(2f, 0f);

            Assert.IsTrue(mercy.IsGood);
            Assert.IsFalse(mercy.IsEvil);
        }

        [Test]
        public void NegativeX_IsEvil()
        {
            var eternity = new AlignmentVector(-2f, -1f);

            Assert.IsTrue(eternity.IsEvil);
            Assert.IsTrue(eternity.IsChaotic);
            Assert.AreEqual(AlignmentQuadrant.ChaoticEvil, eternity.Quadrant);
        }

        [Test]
        public void Redemption_LandsOrderedGood()
        {
            var redemption = new AlignmentVector(2f, 2f);

            Assert.AreEqual(AlignmentQuadrant.OrderedGood, redemption.Quadrant);
        }

        [Test]
        public void Choices_AccumulateOnTheTrack()
        {
            var track = new AlignmentTrack();

            track.Apply(new AlignmentVector(2f, 2f));    // 救贖
            track.Apply(new AlignmentVector(-1f, -1f));  // 沉淪

            Assert.AreEqual(1f, track.Current.X);
            Assert.AreEqual(1f, track.Current.Y);
            Assert.AreEqual(AlignmentQuadrant.OrderedGood, track.Quadrant);
        }

        [Test]
        public void EnoughDarkChoices_FlipTheQuadrant()
        {
            var track = new AlignmentTrack();

            track.Apply(new AlignmentVector(2f, 0f));    // 慈悲
            track.Apply(new AlignmentVector(-2f, -1f));  // 永恆
            track.Apply(new AlignmentVector(-2f, 1f));   // 瘋狂

            Assert.IsTrue(track.Current.IsEvil);
        }
    }
}