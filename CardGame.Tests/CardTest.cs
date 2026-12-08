using CardGame;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CardGame.Tests
{

    [TestClass]
    public class CardTests
    {
        // Проверяет, что карта Лучника призывает существо владельцу и наносит 1 урон противнику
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

        // Проверяет, что огненный шар наносит урон только противнику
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

        // Проверяет, что в списке эффектов Лучника сначала стоит призыв, а затем урон
        [TestMethod]
        public void CardKeepsItsEffectsTest()
        {
            Card card = CardFactory.CreateArcher();

            Assert.AreEqual(2, card.Effects.Count);
            Assert.IsInstanceOfType(card.Effects[0], typeof(SummonEffect));
            Assert.IsInstanceOfType(card.Effects[1], typeof(DamageEffect));
        }

        // Проверяет, что розыгрыш карты без эффектов не вызывает призыв или урон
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
