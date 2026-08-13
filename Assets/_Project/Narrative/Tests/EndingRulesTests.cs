using System.Collections.Generic;
using NUnit.Framework;
using Reise.Narrative;

namespace Reise.Narrative.Tests
{
    public class EndingRulesTests
    {
        static readonly AlignmentVector Good = new AlignmentVector(3f, 1f);
        static readonly AlignmentVector Evil = new AlignmentVector(-3f, 1f);

        [Test]
        public void NothingHappened_MeansNoEnding()
        {
            var rules = new EndingRules();

            Assert.IsNull(rules.Evaluate(new List<string>(), AlignmentVector.Origin, false));
        }

        [Test]
        public void Overflow_EndsTheRun()
        {
            var rules = new EndingRules();

            Assert.AreEqual(EndingRules.Collapse,
                rules.Evaluate(new List<string>(), Good, true));
        }

        [Test]
        public void CrownPlusGood_IsCoronation()
        {
            var rules = new EndingRules();

            Assert.AreEqual(EndingRules.Coronation,
                rules.Evaluate(new List<string> { "crown" }, Good, false));
        }

        [Test]
        public void CrownWhileEvil_IsNotEnough()
        {
            var rules = new EndingRules();

            Assert.IsNull(rules.Evaluate(new List<string> { "crown" }, Evil, false));
        }

        [Test]
        public void OtherCoins_DoNotCrownYou()
        {
            var rules = new EndingRules();

            Assert.IsNull(rules.Evaluate(new List<string> { "greed", "redemption" }, Good, false));
        }

        [Test]
        public void Collapse_WinsOverCoronation()
        {
            var rules = new EndingRules();

            Assert.AreEqual(EndingRules.Collapse,
                rules.Evaluate(new List<string> { "crown" }, Good, true));
        }
    }
}