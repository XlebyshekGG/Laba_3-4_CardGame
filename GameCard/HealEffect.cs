using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CardGame
{
    public class HealEffect : IEffect
    {
        public int Amount { get; private set; }

        public HealEffect(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Лечение не может быть отрицательным.");
            }

            Amount = amount;
        }

        public void Apply(IPlayer owner, IPlayer opponent)
        {
            owner.Heal(Amount);
        }
    }
}
