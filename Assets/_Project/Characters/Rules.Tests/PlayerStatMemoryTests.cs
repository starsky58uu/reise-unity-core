using NUnit.Framework;
using Reise.Core;

namespace Reise.Characters.Tests
{
    public class PlayerStatMemoryTests
    {
        [SetUp]
        public void SetUp()
        {
            PlayerStatMemory.Clear();
        }

        [TearDown]
        public void TearDown()
        {
            PlayerStatMemory.Clear();
        }

        [Test]
        public void Remember_StoresBlockAndConfirmedFlag()
        {
            var block = new StatBlock(4, 3, 2, 1, 10);

            PlayerStatMemory.Remember(block);

            Assert.IsTrue(PlayerStatMemory.HasConfirmed);
            Assert.AreEqual(4, PlayerStatMemory.Block.Get(StatType.Attack));
            Assert.AreEqual(10, PlayerStatMemory.Block.Get(StatType.Intelligence));
        }

        [Test]
        public void Clear_DropsConfirmedSpend()
        {
            PlayerStatMemory.Remember(new StatBlock(1, 0, 0, 0, 0));

            PlayerStatMemory.Clear();

            Assert.IsFalse(PlayerStatMemory.HasConfirmed);
            Assert.AreEqual(0, PlayerStatMemory.Block.Get(StatType.Attack));
        }
    }
}
