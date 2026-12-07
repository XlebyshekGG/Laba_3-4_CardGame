using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CardGame
{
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
