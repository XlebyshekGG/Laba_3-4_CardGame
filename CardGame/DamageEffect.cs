using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CardGame
{
    // Наносит герою противника заданное количество урона
    public class DamageEffect : IEffect
    {
        public int Amount { get; set; }

        public DamageEffect()
        {
        }

        public DamageEffect(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount));
            }
            Amount = amount;
        }

        public void Apply(IPlayer owner, IPlayer opponent)
        {
            opponent.TakeDamage(Amount);
        }
    }
}
