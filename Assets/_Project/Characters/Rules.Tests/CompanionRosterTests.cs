using NUnit.Framework;
using Reise.Core;

namespace Reise.Characters.Tests
{
    public class CompanionRosterTests
    {
        [Test]
        public void AllTenCompanions_TotalTwentyPoints()
        {
            Assert.AreEqual(10, CompanionRoster.All.Length);

            foreach (var companion in CompanionRoster.All)
            {
                Assert.AreEqual(20, companion.TotalPoints, companion.CharacterId);
            }
        }

        [Test]
        public void FiveCompanions_AreAvailableAtStart()
        {
            var count = 0;
            foreach (var companion in CompanionRoster.All)
            {
                if (companion.AvailableAtStart)
                {
                    count++;
                }
            }

            Assert.AreEqual(5, count);
            Assert.IsTrue(CompanionRoster.IsAvailableAtStart("reia"));
            Assert.IsFalse(CompanionRoster.IsAvailableAtStart("claire"));
        }

        [Test]
        public void TryGet_ReiaMatchesDesignerSheet()
        {
            Assert.IsTrue(CompanionRoster.TryGet("reia", out var reia));
            Assert.AreEqual(2, reia.Stats.Get(StatType.Attack));
            Assert.AreEqual(3, reia.Stats.Get(StatType.Stamina));
            Assert.AreEqual(3, reia.Stats.Get(StatType.Agility));
            Assert.AreEqual(7, reia.Stats.Get(StatType.Wisdom));
            Assert.AreEqual(5, reia.Stats.Get(StatType.Intelligence));
        }
    }
}
