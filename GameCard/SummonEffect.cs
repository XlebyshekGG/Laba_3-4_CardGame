using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace CardGame
{
    public class SummonEffect : IEffect
    {
        public string Name { get; private set; }
        public int Attack { get; private set; }
        public int Health { get; private set; }

        [JsonConstructor]
        public SummonEffect(string name, int attack, int health)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Имя существа не может быть пустым.", nameof(name));
            }

            if (attack < 0 || health <= 0)
            {
                throw new ArgumentException("Некорректные характеристики призываемого существа.");
            }

            Name = name;
            Attack = attack;
            Health = health;
        }

        public void Apply(IPlayer owner, IPlayer opponent)
        {
            Creature creature = new Creature(Name, Attack, Health);
            owner.Summon(creature);
        }
    }
}
