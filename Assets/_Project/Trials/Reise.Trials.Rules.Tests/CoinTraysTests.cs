using NUnit.Framework;

namespace Reise.Trials.Tests
{
    public class CoinTraysTests
    {
        static CoinTrays DemoTrays()
        {
            return new CoinTrays(new[] { "crown", "greed", "redemption" });
        }

        [Test]
        public void NewTrays_KeepEveryCoinInBone()
        {
            var trays = DemoTrays();

            Assert.AreEqual(3, trays.BoneCount);
            Assert.AreEqual(0, trays.Silver.Count);
            Assert.AreEqual(0, trays.Gold.Count);
        }

        [Test]
        public void ReleaseNextCoin_MovesCoinsInOrder()
        {
            var trays = DemoTrays();

            Assert.AreEqual("crown", trays.ReleaseNextCoin());
            Assert.AreEqual("greed", trays.ReleaseNextCoin());
            Assert.AreEqual(1, trays.BoneCount);
        }

        [Test]
        public void CompleteTrial_MovesCoinToGold()
        {
            var trays = DemoTrays();
            trays.ReleaseNextCoin();

            Assert.IsTrue(trays.CompleteTrial("crown"));
            Assert.AreEqual(0, trays.Silver.Count);
            Assert.AreEqual("crown", trays.Gold[0]);
        }

        [Test]
        public void ThirdCoin_OverflowsTheSilverTray()
        {
            var trays = DemoTrays();
            trays.ReleaseNextCoin();
            trays.ReleaseNextCoin();

            Assert.IsNull(trays.ReleaseNextCoin());
            Assert.IsTrue(trays.IsOverflowed);
        }

        [Test]
        public void OverflowingCoin_StaysInTheBoneTray()
        {
            var trays = DemoTrays();
            trays.ReleaseNextCoin();
            trays.ReleaseNextCoin();

            trays.ReleaseNextCoin();

            Assert.AreEqual(2, trays.Silver.Count);
            Assert.AreEqual(1, trays.BoneCount);
        }

        [Test]
        public void CompletingATrial_MakesRoomForTheNextCoin()
        {
            var trays = DemoTrays();
            trays.ReleaseNextCoin();
            trays.ReleaseNextCoin();
            trays.CompleteTrial("crown");

            Assert.AreEqual("redemption", trays.ReleaseNextCoin());
            Assert.IsFalse(trays.IsOverflowed);
        }

        [Test]
        public void CompleteTrial_IgnoresUnknownCoin()
        {
            var trays = DemoTrays();

            Assert.IsFalse(trays.CompleteTrial("not_a_coin"));
        }

        [Test]
        public void ReleaseNextCoin_ReturnsNullWhenBoneIsEmpty()
        {
            var trays = new CoinTrays(new[] { "crown" });
            trays.ReleaseNextCoin();

            Assert.IsNull(trays.ReleaseNextCoin());
            Assert.IsFalse(trays.IsOverflowed);
        }
    }
}