using NUnit.Framework;
using Reise.Core;

namespace Reise.Characters.Tests
{
    public class PointBuyTests
    {
        [Test]
        public void NewPointBuy_HasFullBudget()
        {
            var buy = new PointBuy();

            Assert.AreEqual(PointBuy.Budget, buy.Remaining);
            Assert.AreEqual(0, buy.Spent);
            Assert.IsFalse(buy.CanConfirm);
        }

        [Test]
        public void TryIncrease_SpendsOnePoint()
        {
            var buy = new PointBuy();

            Assert.IsTrue(buy.TryIncrease(StatType.Attack));

            Assert.AreEqual(1, buy.Get(StatType.Attack));
            Assert.AreEqual(19, buy.Remaining);
        }

        [Test]
        public void TryDecrease_DoesNotGoBelowFloor()
        {
            var buy = new PointBuy();

            Assert.IsFalse(buy.TryDecrease(StatType.Wisdom));
            Assert.AreEqual(0, buy.Get(StatType.Wisdom));
        }

        [Test]
        public void TryIncrease_StopsWhenBudgetIsSpent()
        {
            var buy = new PointBuy();
            for (var i = 0; i < PointBuy.Budget; i++)
            {
                Assert.IsTrue(buy.TryIncrease(StatType.Stamina));
            }

            Assert.IsFalse(buy.TryIncrease(StatType.Stamina));
            Assert.AreEqual(PointBuy.Budget, buy.Get(StatType.Stamina));
            Assert.IsTrue(buy.CanConfirm);
        }

        [Test]
        public void Reset_ReturnsUnspentBudget()
        {
            var buy = new PointBuy();
            buy.TryIncrease(StatType.Agility);
            buy.TryIncrease(StatType.Intelligence);

            buy.Reset();

            Assert.AreEqual(PointBuy.Budget, buy.Remaining);
            Assert.AreEqual(0, buy.Get(StatType.Agility));
        }

        [Test]
        public void ToBlock_SnapshotsAllFiveStats()
        {
            var buy = new PointBuy();
            for (var i = 0; i < 4; i++)
            {
                buy.TryIncrease(StatType.Attack);
            }

            for (var i = 0; i < 3; i++)
            {
                buy.TryIncrease(StatType.Wisdom);
            }

            for (var i = 0; i < 13; i++)
            {
                buy.TryIncrease(StatType.Intelligence);
            }

            var block = buy.ToBlock();

            Assert.AreEqual(4, block.Get(StatType.Attack));
            Assert.AreEqual(0, block.Get(StatType.Stamina));
            Assert.AreEqual(3, block.Get(StatType.Wisdom));
            Assert.AreEqual(13, block.Get(StatType.Intelligence));
            Assert.IsTrue(buy.CanConfirm);
        }
    }
}
