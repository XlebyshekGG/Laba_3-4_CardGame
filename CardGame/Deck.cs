using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CardGame
{
    // Порядок списка задаёт порядок взятия карт после сохранения и загрузки
    public class Deck
    {
        [JsonInclude]
        public List<ICard> Cards { get; private set; }

        public Deck()
        {
            Cards = new List<ICard>();
        }

        public Deck(List<ICard> cards)
        {
            Cards = cards ?? new List<ICard>();
        }

        public int Count
        {
            get { return Cards.Count; }
        }

        public bool IsEmpty
        {
            get { return Cards.Count == 0; }
        }
        // Возвращает первую карту списка и удаляет её из колоды
        public ICard? Draw()
        {
            if (Cards.Count == 0)
            {
                return null;
            }

            ICard card = Cards[0];
            Cards.RemoveAt(0);
            return card;
        }
        public void Shuffle(Random random)
        {
            if (random == null)
            {
                throw new ArgumentNullException(nameof(random));
            }

            // Перемешивает колоду, выбирая для каждой позиции карту из оставшегося диапазона
            for (int i = Cards.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);

                ICard temporary = Cards[i];
                Cards[i] = Cards[j];
                Cards[j] = temporary;
            }
        }
    }
}
