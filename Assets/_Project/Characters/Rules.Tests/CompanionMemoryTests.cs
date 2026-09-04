using NUnit.Framework;

namespace Reise.Characters.Tests
{
    public class CompanionMemoryTests
    {
        [SetUp]
        public void SetUp()
        {
            CompanionMemory.Clear();
        }

        [TearDown]
        public void TearDown()
        {
            CompanionMemory.Clear();
        }

        [Test]
        public void Remember_StoresIdAndPickedFlag()
        {
            CompanionMemory.Remember("reia");

            Assert.IsTrue(CompanionMemory.HasPicked);
            Assert.AreEqual("reia", CompanionMemory.CharacterId);
        }

        [Test]
        public void Clear_DropsThePick()
        {
            CompanionMemory.Remember("astrope");

            CompanionMemory.Clear();

            Assert.IsFalse(CompanionMemory.HasPicked);
            Assert.IsNull(CompanionMemory.CharacterId);
        }
    }
}
