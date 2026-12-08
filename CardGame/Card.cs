using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CardGame
{
    // Карта. Хранит название и список эффектов в порядке применения
    public class Card : ICard
    {
        public string Name { get; private set; }

        [JsonInclude]
        public List<IEffect> Effects { get; private set; }

        [JsonConstructor]
        public Card(string name, List<IEffect> effects)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Имя карты не может быть пустым.", nameof(name));
            }

            Name = name;
            Effects = effects ?? new List<IEffect>();
        }

        public Card(string name) : this(name, new List<IEffect>())
        {
        }

        // Передаём каждому эффекту владельца карты и его противника
        public void Play(IPlayer owner, IPlayer opponent)
        {
            foreach (IEffect effect in Effects)
            {
                effect.Apply(owner, opponent);
            }
        }
    }
}
