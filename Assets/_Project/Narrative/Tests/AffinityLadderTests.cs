using NUnit.Framework;
using Reise.Characters;
using Reise.Core;

namespace Reise.Narrative.Tests
{
    public class AffinityLadderTests
    {
        static AffinityLadder Ladder() => AffinityLadder.Default();

        [TestCase(-1, AffinityLevel.Hostile)]
        [TestCase(0, AffinityLevel.Stranger)]
        [TestCase(19, AffinityLevel.Stranger)]
        [TestCase(20, AffinityLevel.Acquaintance)]
        [TestCase(40, AffinityLevel.Neutral)]
        [TestCase(59, AffinityLevel.Neutral)]
        [TestCase(60, AffinityLevel.Familiar)]
        [TestCase(80, AffinityLevel.Close)]
        [TestCase(99, AffinityLevel.Close)]
        [TestCase(100, AffinityLevel.Devotion)]
        public void LevelFor_MatchesTheDesignTable(int value, AffinityLevel expected)
        {
            Assert.AreEqual(expected, Ladder().LevelFor(value));
        }

        [Test]
        public void Clamp_KeepsValuesInRange()
        {
            Assert.AreEqual(100, AffinityLadder.Clamp(9999));
            Assert.AreEqual(-100, AffinityLadder.Clamp(-9999));
        }

        [Test]
        public void Track_StartsAtItsSeedValue()
        {
            var track = new AffinityTrack("dongri", 40, Ladder());

            Assert.AreEqual(40, track.Value);
            Assert.AreEqual(AffinityLevel.Neutral, track.Level);
        }

        [Test]
        public void Track_LevelFollowsTheValue()
        {
            var track = new AffinityTrack("dongri", 59, Ladder());

            track.Add(1);

            Assert.AreEqual(AffinityLevel.Familiar, track.Level);
        }

        [Test]
        public void Track_CannotGoAboveDevotion()
        {
            var track = new AffinityTrack("yvelin", 95, Ladder());

            track.Add(50);

            Assert.AreEqual(100, track.Value);
        }
    }
}