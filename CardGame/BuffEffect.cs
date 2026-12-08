using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CardGame
{
    // Передаёт бонусы к атаке и здоровью первому существу владельца карты
    public class BuffEffect : IEffect
    {
        public int AttackBonus { get; private set; }
        public int HealthBonus { get; private set; }

        public BuffEffect(int attackBonus, int healthBonus)
        {
            if (attackBonus < 0 || healthBonus < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(attackBonus), "Бонусы не могут быть отрицательными.");
            }

            AttackBonus = attackBonus;
            HealthBonus = healthBonus;
        }

        public void Apply(IPlayer owner, IPlayer opponent)
        {
            owner.BuffFirstCreature(AttackBonus, HealthBonus);
        }
    }
}
