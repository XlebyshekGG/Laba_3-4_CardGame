using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace CardGame
{
    // Восстанавливает здоровье героя, разыгравшего карту
    public class HealEffect : IEffect
    {
        public int Amount { get; private set; }

        [JsonConstructor]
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
