using NUnit.Framework;

namespace Reise.Trials.Tests
{
    public class HourglassTests
    {
        [Test]
        public void NewHourglass_StartsAtFive()
        {
            var hourglass = new Hourglass();

            Assert.AreEqual(5, hourglass.TurnsUntilCoin);
        }

        [Test]
        public void Tick_CountsDown()
        {
            var hourglass = new Hourglass();

            hourglass.Tick();

            Assert.AreEqual(4, hourglass.TurnsUntilCoin);
        }

        [Test]
        public void FirstFourTicks_DoNotReleaseCoin()
        {
            var hourglass = new Hourglass();

            for (int i = 0; i < 4; i++)
            {
                Assert.IsFalse(hourglass.Tick());
            }
        }

        [Test]
        public void FifthTick_ReleasesCoinAndResets()
        {
            var hourglass = new Hourglass();
            for (int i = 0; i < 4; i++)
            {
                hourglass.Tick();
            }

            Assert.IsTrue(hourglass.Tick());
            Assert.AreEqual(5, hourglass.TurnsUntilCoin);
        }

        [Test]
        public void TenTicks_ReleaseTwoCoins()
        {
            var hourglass = new Hourglass();
            int coins = 0;

            for (int i = 0; i < 10; i++)
            {
                if (hourglass.Tick())
                {
                    coins++;
                }
            }

            Assert.AreEqual(2, coins);
        }
    }
}