using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CardGame
{
    // Хранит здоровье героя, колоду, руку и существ одного игрока
    public class Player : IPlayer
    {
        public const int StartHealth = 20;

        public string Name { get; private set; }
        public int Health { get; private set; }
        public int MaxHealth { get; private set; }

        public Deck Deck { get; private set; }

        public List<ICard> Hand { get; private set; }

        public List<Creature> Board { get; private set; }

        public Player(string name, Deck deck)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Имя игрока не может быть пустым.", nameof(name));
            }

            Name = name;
            Health = StartHealth;
            MaxHealth = StartHealth;
            Deck = deck ?? new Deck();
            Hand = new List<ICard>();
            Board = new List<Creature>();
        }

        // При загрузке используем сохранённые здоровье, колоду, руку и стол
        [JsonConstructor]
        public Player(string name, int health, int maxHealth, Deck deck,
            List<ICard> hand, List<Creature> board)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Имя игрока не может быть пустым.", nameof(name));
            }

            if (maxHealth <= 0 || health < 0 || health > maxHealth)
            {
                throw new ArgumentException("Некорректное здоровье игрока.");
            }

            Name = name;
            Health = health;
            MaxHealth = maxHealth;
            Deck = deck ?? new Deck();
            Hand = hand ?? new List<ICard>();
            Board = board ?? new List<Creature>();
        }

        // Переносит верхнюю карту в руку или возвращает false, если колода пуста
        public bool DrawCard()
        {
            ICard? card = Deck.Draw();
            if (card == null)
            {
                return false;
            }

            Hand.Add(card);
            return true;
        }

        // Нулевое здоровье означает поражение героя
        public void TakeDamage(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount));
            }

            Health -= amount;
            if (Health < 0)
            {
                Health = 0;
            }
        }

        // Лечение ограничено максимальным здоровьем героя
        public void Heal(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount));
            }

            Health += amount;
            if (Health > MaxHealth)
            {
                Health = MaxHealth;
            }
        }

        public void Summon(Creature creature)
        {
            if (creature == null)
            {
                throw new ArgumentNullException(nameof(creature));
            }

            Board.Add(creature);
        }

        // Усиливает первое существо, если на столе есть хотя бы одно
        public void BuffFirstCreature(int attackBonus, int healthBonus)
        {
            if (Board.Count == 0)
            {
                return;
            }

            Board[0].Buff(attackBonus, healthBonus);
        }

        public void RemoveDeadCreatures()
        {
            // Идём с конца, чтобы удаление не сдвигало индексы ещё не проверенных существ
            for (int i = Board.Count - 1; i >= 0; i--)
            {
                if (!Board[i].IsAlive())
                {
                    Board.RemoveAt(i);
                }
            }
        }

        public void ResetAttacks()
        {
            foreach (Creature creature in Board)
            {
                creature.ResetAttack();
            }
        }

        public bool IsAlive()
        {
            return Health > 0;
        }
    }
}
