using CardGame;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CardGame.Tests
{
    [TestClass]
    public class GameTests
    {
        [TestMethod]
        public void StartDealsCardsTest()
        {
            Game game = CreateGame();

            Assert.AreEqual(4, game.Players[0].Hand.Count);
            Assert.AreEqual(3, game.Players[1].Hand.Count);
            Assert.AreEqual(8, game.Players[0].Deck.Count);
            Assert.AreEqual(0, game.CurrentIndex);
            Assert.IsNull(game.GetResult());
        }

        [TestMethod]
        public void OneCardPerTurnTest()
        {
            Game game = CreateGame();

            game.PlayCard(0);
            Assert.IsTrue(game.CardPlayed);
            Assert.AreEqual(3, game.Players[0].Hand.Count);

            Assert.ThrowsException<InvalidOperationException>(() => game.PlayCard(0));
            Assert.AreEqual(3, game.Players[0].Hand.Count);
        }

        [TestMethod]
        public void CardCanBePlayedNextTurnTest()
        {
            Game game = CreateGame();

            game.PlayCard(0);
            game.EndTurn();
            game.EndTurn();

            Assert.IsFalse(game.CardPlayed);
            game.PlayCard(0);
            Assert.IsTrue(game.CardPlayed);
        }

        [TestMethod]
        public void WrongHandIndexChangesNothingTest()
        {
            Game game = CreateGame();
            int handCount = game.Players[0].Hand.Count;

            Assert.ThrowsException<ArgumentOutOfRangeException>(() => game.PlayCard(99));

            Assert.AreEqual(handCount, game.Players[0].Hand.Count);
            Assert.IsFalse(game.CardPlayed);
        }

        [TestMethod]
        public void EndTurnSwitchesPlayerTest()
        {
            Game game = CreateGame();

            game.EndTurn();

            Assert.AreEqual(1, game.CurrentIndex);
            Assert.AreEqual(4, game.Players[1].Hand.Count);
            Assert.AreEqual(8, game.Players[1].Deck.Count);
        }

        [TestMethod]
        public void CreaturesDamageEachOtherTest()
        {
            Game game = CreateGame();
            game.Players[0].Summon(new Creature("Гоблин", 2, 3));
            game.Players[1].Summon(new Creature("Рыцарь", 3, 5));

            game.AttackCreature(0, 0);

            Assert.AreEqual(0, game.Players[0].Board.Count);
            Assert.AreEqual(1, game.Players[1].Board.Count);
            Assert.AreEqual(3, game.Players[1].Board[0].Health);
        }

        [TestMethod]
        public void CreatureAttacksOnlyOnceTest()
        {
            Game game = CreateGame();
            game.Players[0].Summon(new Creature("Рыцарь", 3, 5));
            game.Players[1].Summon(new Creature("Гоблин", 2, 3));

            game.AttackCreature(0, 0);

            Assert.AreEqual(1, game.Players[0].Board.Count);
            Assert.AreEqual(3, game.Players[0].Board[0].Health);

            Assert.ThrowsException<InvalidOperationException>(() => game.AttackPlayer(0));
            Assert.AreEqual(Player.StartHealth, game.Players[1].Health);
        }

        [TestMethod]
        public void AttackOnPlayerTest()
        {
            Game game = CreateGame();
            game.Players[0].Summon(new Creature("Гоблин", 2, 3));

            game.AttackPlayer(0);

            Assert.AreEqual(Player.StartHealth - 2, game.Players[1].Health);
            Assert.AreEqual(Player.StartHealth, game.Players[0].Health);
            Assert.AreEqual(3, game.Players[1].Hand.Count);
        }

        [TestMethod]
        public void PlayerWithCreaturesCannotBeAttackedTest()
        {
            Game game = CreateGame();
            game.Players[0].Summon(new Creature("Рыцарь", 3, 5));
            game.Players[1].Summon(new Creature("Гоблин", 2, 3));

            Assert.ThrowsException<InvalidOperationException>(() => game.AttackPlayer(0));

            Assert.AreEqual(Player.StartHealth, game.Players[1].Health);
            Assert.IsFalse(game.Players[0].Board[0].HasAttacked);
        }

        [TestMethod]
        public void GameEndsAfterHeroDeathTest()
        {
            Game game = CreateGame();
            game.Players[0].Summon(new Creature("Рыцарь", 3, 5));
            game.Players[1].TakeDamage(18);

            game.AttackPlayer(0);

            Assert.AreEqual(0, game.Players[1].Health);
            Assert.AreEqual("Игрок 1", game.GetResult());
            Assert.ThrowsException<InvalidOperationException>(() => game.EndTurn());
            Assert.ThrowsException<InvalidOperationException>(() => game.PlayCard(0));
        }

        [TestMethod]
        public void DrawAfterTwoIdleTurnsTest()
        {
            Player first = new Player("Игрок 1", new Deck());
            Player second = new Player("Игрок 2", new Deck());
            Game game = new Game(first, second);
            game.Start();

            game.EndTurn();
            Assert.IsNull(game.GetResult());

            game.EndTurn();
            Assert.AreEqual("Ничья", game.GetResult());
        }

        [TestMethod]
        public void WrongCreatureIndexChangesNothingTest()
        {
            Game game = CreateGame();
            game.Players[0].Summon(new Creature("Гоблин", 2, 3));
            game.Players[1].Summon(new Creature("Рыцарь", 3, 5));

            Assert.ThrowsException<ArgumentOutOfRangeException>(() => game.AttackCreature(5, 0));

            Assert.AreEqual(3, game.Players[0].Board[0].Health);
            Assert.AreEqual(5, game.Players[1].Board[0].Health);
        }

        private static Game CreateGame()
        {
            Player first = new Player("Игрок 1", new Deck(CardFactory.CreateStartingDeck()));
            Player second = new Player("Игрок 2", new Deck(CardFactory.CreateStartingDeck()));
            Game game = new Game(first, second);
            game.Start();
            return game;
        }
    }
}
