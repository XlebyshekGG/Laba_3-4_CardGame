using CardGame;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CardGane.Tests
{

    [TestClass]
    public class CardTests
    {
        [TestMethod]
        public void CardPlaysAllEffectsInOrderTest()
        {
            FakePlayer owner = new FakePlayer();
            FakePlayer opponent = new FakePlayer();

            Card archer = CardFactory.CreateArcher();
            archer.Play(owner, opponent);

            Assert.AreEqual(1, owner.Creatures.Count);
            Assert.AreEqual("Лучник", owner.Creatures[0].Name);
            Assert.AreEqual(1, opponent.DamageTaken);
        }

        [TestMethod]
        public void FireballDamagesOpponentOnlyTest()
        {
            FakePlayer owner = new FakePlayer();
            FakePlayer opponent = new FakePlayer();

            Card fireball = CardFactory.CreateFireball();
            fireball.Play(owner, opponent);

            Assert.AreEqual(3, opponent.DamageTaken);
            Assert.AreEqual(0, owner.DamageTaken);
            Assert.AreEqual(0, owner.Creatures.Count);
        }

        [TestMethod]
        public void CardKeepsItsEffectsTest()
        {
            Card card = CardFactory.CreateArcher();

            Assert.AreEqual(2, card.Effects.Count);
            Assert.IsInstanceOfType(card.Effects[0], typeof(SummonEffect));
            Assert.IsInstanceOfType(card.Effects[1], typeof(DamageEffect));
        }

        [TestMethod]
        public void EmptyCardDoesNothingTest()
        {
            FakePlayer owner = new FakePlayer();
            FakePlayer opponent = new FakePlayer();

            Card card = new Card("Пустая");
            card.Play(owner, opponent);

            Assert.AreEqual(0, owner.Creatures.Count);
            Assert.AreEqual(0, opponent.DamageTaken);
        }
    }

}
