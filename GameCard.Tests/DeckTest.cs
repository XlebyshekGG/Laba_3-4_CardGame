using CardGame;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CardGane.Tests
{
    [TestClass]
    public class DeckTests
    {
        [TestMethod]
        public void DrawReturnsTopCardTest()
        {
            List<ICard> cards = new List<ICard>();
            cards.Add(CardFactory.CreateGoblin());
            cards.Add(CardFactory.CreateKnight());
            Deck deck = new Deck(cards);

            ICard? first = deck.Draw();
            ICard? second = deck.Draw();

            Assert.IsNotNull(first);
            Assert.IsNotNull(second);
            Assert.AreEqual("Гоблин", first.Name);
            Assert.AreEqual("Рыцарь", second.Name);
            Assert.AreEqual(0, deck.Count);
        }

        [TestMethod]
        public void EmptyDeckReturnsNullTest()
        {
            Deck deck = new Deck();

            Assert.IsNull(deck.Draw());
            Assert.IsTrue(deck.IsEmpty);
        }

        [TestMethod]
        public void ShuffleKeepsAllCardsTest()
        {
            Deck deck = new Deck(CardFactory.CreateStartingDeck());
            Random random = new Random(42);

            deck.Shuffle(random);

            Assert.AreEqual(12, deck.Count);
            Assert.AreEqual(2, CountCards(deck, "Гоблин"));
            Assert.AreEqual(2, CountCards(deck, "Лучник"));
            Assert.AreEqual(2, CountCards(deck, "Огненный шар"));
        }

        private static int CountCards(Deck deck, string name)
        {
            int count = 0;

            foreach (ICard card in deck.Cards)
            {
                if (card.Name == name)
                {
                    count++;
                }
            }

            return count;
        }
    }
}
