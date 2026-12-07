using CardGame;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CardGane.Tests
{
    [TestClass]
    public class GameStorageTests
    {
        [TestMethod]
        public void SaveAndLoadGameTest()
        {
            Game game = CreateGame();
            game.PlayCard(2);
            game.EndTurn();

            string path = CreatePath();
            try
            {
                GameStorage.Save(game, path);
                Game loaded = GameStorage.Load(path);

                Assert.AreEqual(2, loaded.Players.Count);
                Assert.AreEqual(game.CurrentIndex, loaded.CurrentIndex);
                Assert.AreEqual(17, loaded.Players[1].Health);
                Assert.AreEqual(game.Players[0].Hand.Count, loaded.Players[0].Hand.Count);
                Assert.AreEqual(game.Players[0].Deck.Count, loaded.Players[0].Deck.Count);
                Assert.AreEqual("Игрок 1", loaded.Players[0].Name);
            }
            finally
            {
                File.Delete(path);
            }
        }

        [TestMethod]
        public void EffectsAndCreaturesSurviveSerializationTest()
        {
            Game game = CreateGame();
            game.CurrentPlayer.Hand.Add(CardFactory.CreateArcher());
            game.CurrentPlayer.Summon(new Creature("Гоблин", 2, 3));
            game.CurrentPlayer.Board[0].TakeDamage(1);
            game.CurrentPlayer.Board[0].MarkAttacked();

            string path = CreatePath();
            try
            {
                GameStorage.Save(game, path);
                Game loaded = GameStorage.Load(path);

                Player first = loaded.Players[0];
                Assert.AreEqual(2, first.Board[0].Health);
                Assert.AreEqual(3, first.Board[0].MaxHealth);
                Assert.IsTrue(first.Board[0].HasAttacked);

                Card archer = (Card)first.Hand[first.Hand.Count - 1];
                Assert.AreEqual("Лучник", archer.Name);
                Assert.AreEqual(2, archer.Effects.Count);
                Assert.IsInstanceOfType(archer.Effects[0], typeof(SummonEffect));
                Assert.IsInstanceOfType(archer.Effects[1], typeof(DamageEffect));
            }
            finally
            {
                File.Delete(path);
            }
        }

        [TestMethod]
        public void LoadMissingFileTest()
        {
            string path = CreatePath();

            Assert.ThrowsException<FileNotFoundException>(() => GameStorage.Load(path));
        }

        [TestMethod]
        public void LoadBrokenFileTest()
        {
            string path = CreatePath();
            try
            {
                File.WriteAllText(path, "{ это не JSON");

                Assert.ThrowsException<JsonException>(() => GameStorage.Load(path));
            }
            finally
            {
                File.Delete(path);
            }
        }

        [TestMethod]
        public void LoadInvalidStateTest()
        {
            Game game = CreateGame();
            string path = CreatePath();
            try
            {
                GameStorage.Save(game, path);
                string json = File.ReadAllText(path);
                json = json.Replace("\"CurrentIndex\": 0", "\"CurrentIndex\": 5");
                File.WriteAllText(path, json);

                Assert.ThrowsException<InvalidOperationException>(() => GameStorage.Load(path));
            }
            finally
            {
                File.Delete(path);
            }
        }

        private static Game CreateGame()
        {
            Player first = new Player("Игрок 1", new Deck(CardFactory.CreateStartingDeck()));
            Player second = new Player("Игрок 2", new Deck(CardFactory.CreateStartingDeck()));
            Game game = new Game(first, second);
            game.Start();
            return game;
        }

        private static string CreatePath()
        {
            return Path.Combine(Path.GetTempPath(), "cardgame_" + Guid.NewGuid().ToString("N") + ".json");
        }
    }
}
