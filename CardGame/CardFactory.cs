using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CardGame
{
    // Собирает готовые карты из эффектов, задавая параметры каждой карты
    public static class CardFactory
    {
        public static List<ICard> CreateStartingDeck()
        {
            List<ICard> cards = new List<ICard>();

            // По два экземпляра каждой из шести карт дают колоду из 12 карт
            for (int copy = 1; copy <= 2; copy++)
            {
                cards.Add(CreateGoblin());
                cards.Add(CreateKnight());
                cards.Add(CreateFireball());
                cards.Add(CreateHealing());
                cards.Add(CreateBuff());
                cards.Add(CreateArcher());
            }

            return cards;
        }

        public static Card CreateGoblin()
        {
            List<IEffect> effects = new List<IEffect>();
            effects.Add(new SummonEffect("Гоблин", 2, 3));
            return new Card("Гоблин", effects);
        }

        public static Card CreateKnight()
        {
            List<IEffect> effects = new List<IEffect>();
            effects.Add(new SummonEffect("Рыцарь", 3, 5));
            return new Card("Рыцарь", effects);
        }

        public static Card CreateFireball()
        {
            List<IEffect> effects = new List<IEffect>();
            effects.Add(new DamageEffect(3));
            return new Card("Огненный шар", effects);
        }

        public static Card CreateHealing()
        {
            List<IEffect> effects = new List<IEffect>();
            effects.Add(new HealEffect(3));
            return new Card("Лечение", effects);
        }

        public static Card CreateBuff()
        {
            List<IEffect> effects = new List<IEffect>();
            effects.Add(new BuffEffect(2, 1));
            return new Card("Усиление", effects);
        }

        // Лучник сначала выходит на стол, затем отдельный эффект наносит 1 урон герою противника
        public static Card CreateArcher()
        {
            List<IEffect> effects = new List<IEffect>();
            effects.Add(new SummonEffect("Лучник", 2, 2));
            effects.Add(new DamageEffect(1));
            return new Card("Лучник", effects);
        }
    }
}
