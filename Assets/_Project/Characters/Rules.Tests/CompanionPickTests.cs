using NUnit.Framework;

namespace Reise.Characters.Tests
{
    public class CompanionPickTests
    {
        [Test]
        public void TrySelect_StartingCompanion_UnlocksConfirm()
        {
            var pick = new CompanionPick();

            Assert.IsFalse(pick.CanConfirm);
            Assert.IsTrue(pick.TrySelect("valeria"));
            Assert.AreEqual("valeria", pick.SelectedId);
            Assert.IsTrue(pick.CanConfirm);
        }

        [Test]
        public void TrySelect_LaterCompanion_IsRejected()
        {
            var pick = new CompanionPick();

            Assert.IsFalse(pick.TrySelect("ignis"));
            Assert.IsFalse(pick.CanConfirm);
        }

        [Test]
        public void TrySelect_CanChangeBeforeConfirm()
        {
            var pick = new CompanionPick();
            pick.TrySelect("reia");

            Assert.IsTrue(pick.TrySelect("daphne"));
            Assert.AreEqual("daphne", pick.SelectedId);
        }
    }
}
