using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CardGame
{
    public class Creature
    {
        public string Name { get; set; }
        public int Attack { get; set; }
        public int Health { get; set; }
        public int MaxHealth { get; set; }

        public bool HasAttacked { get; set; }

        public Creature()
        {
        }

        public Creature(string name, int attack, int health) 
        {
            if (attack  < 0 || health <= 0)
            {
                throw new ArgumentException("Неккоректные характеристики существа.");
            }

            Name = name;
            Attack = attack;
            Health = health;
            MaxHealth = health;
        }
        public void TakeDamage(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Урон не может быть отрицательным.");
            }
            Health -= amount;
            if (Health < 0)
            {
                Health = 0;
            }
        }

        public void Heal(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Восстановление не может быть отрицательным.");
            }
            Health += amount;
            if (Health > MaxHealth)
            {
                Health = MaxHealth;
            }
        }

        public void Buff(int attackBonus, int healthBonus)
        {
            if (attackBonus < 0 || healthBonus < 0)
            {
                throw new ArgumentException("Бонусы не могут быть отрицательными.");
            }
            Attack += attackBonus;
            Health += healthBonus;
            MaxHealth += healthBonus;
        }

        public bool IsAlive()
        {
            return Health > 0;
        }

        public void MarkAttacked()
        {
            HasAttacked = true;
        }

        public void ResetAttack()
        {
            HasAttacked = false;
        }

    }
}
