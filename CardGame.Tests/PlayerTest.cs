using CardGame;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CardGame.Tests
{
    [TestClass]
    public class PlayerTests
    {
        // Проверяет перенос верхней карты из колоды в руку
        [TestMethod]
        public void DrawCardMovesCardToHandTest()
        {
            Player player = new Player("Игрок 1", new Deck(CardFactory.CreateStartingDeck()));

            bool drawn = player.DrawCard();

            Assert.IsTrue(drawn);
            Assert.AreEqual(1, player.Hand.Count);
            Assert.AreEqual(11, player.Deck.Count);
            Assert.AreEqual("Гоблин", player.Hand[0].Name);
        }

        // Проверяет, что из пустой колоды нельзя взять карту
        [TestMethod]
        public void DrawCardFromEmptyDeckTest()
        {
            Player player = new Player("Игрок 1", new Deck());

            bool drawn = player.DrawCard();

            Assert.IsFalse(drawn);
            Assert.AreEqual(0, player.Hand.Count);
        }

        // Проверяет, что смертельный урон оставляет герою ноль здоровья
        [TestMethod]
        public void DamageDoesNotGoBelowZeroTest()
        {
            Player player = new Player("Игрок 1", new Deck());
            player.TakeDamage(50);

            Assert.AreEqual(0, player.Health);
            Assert.IsFalse(player.IsAlive());
        }

        // Проверяет, что лечение не поднимает здоровье героя выше максимума
        [TestMethod]
        public void HealDoesNotExceedMaxTest()
        {
            Player player = new Player("Игрок 1", new Deck());
            player.TakeDamage(4);
            player.Heal(100);

            Assert.AreEqual(Player.StartHealth, player.Health);
        }

        // Проверяет, что со стола удаляется погибший гоблин и остаётся рыцарь
        [TestMethod]
        public void RemoveDeadCreaturesTest()
        {
            Player player = new Player("Игрок 1", new Deck());
            player.Summon(new Creature("Гоблин", 2, 3));
            player.Summon(new Creature("Рыцарь", 3, 5));

            player.Board[0].TakeDamage(3);
            player.RemoveDeadCreatures();

            Assert.AreEqual(1, player.Board.Count);
            Assert.AreEqual("Рыцарь", player.Board[0].Name);
        }

        // Проверяет сброс флага атаки у существа на столе
        [TestMethod]
        public void ResetAttacksTest()
        {
            Player player = new Player("Игрок 1", new Deck());
            player.Summon(new Creature("Гоблин", 2, 3));
            player.Board[0].MarkAttacked();

            player.ResetAttacks();

            Assert.IsFalse(player.Board[0].HasAttacked);
        }

        // Проверяет, что усиление достаётся первому существу на столе
        [TestMethod]
        public void BuffFirstCreatureOnlyTest()
        {
            Player player = new Player("Игрок 1", new Deck());
            player.Summon(new Creature("Гоблин", 2, 3));
            player.Summon(new Creature("Рыцарь", 3, 5));

            player.BuffFirstCreature(2, 1);

            Assert.AreEqual(4, player.Board[0].Attack);
            Assert.AreEqual(4, player.Board[0].Health);
            Assert.AreEqual(3, player.Board[1].Attack);
        }

        // Проверяет, что усиление оставляет пустой стол пустым
        [TestMethod]
        public void BuffEmptyBoardDoesNothingTest()
        {
            Player player = new Player("Игрок 1", new Deck());

            player.BuffFirstCreature(2, 1);

            Assert.AreEqual(0, player.Board.Count);
        }
    }
}
