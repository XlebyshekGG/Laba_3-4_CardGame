using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CardGame
{
    // Описывает одно существо на столе и его текущее состояние
    public class Creature
    {
        public string Name { get; set; }
        public int Attack { get; set; }
        public int Health { get; set; }
        public int MaxHealth { get; set; }

        // Показывает, потратило ли существо свою атаку
        public bool HasAttacked { get; set; }

        // JSON может создать пустой объект и заполнить его свойства из файла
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
        // Снижаем здоровье до нуля, если урон превышает его остаток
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

        // Лечение восстанавливает здоровье до установленного максимума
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

        // Усиление прибавляет бонус к атаке, текущему и максимальному здоровью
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
