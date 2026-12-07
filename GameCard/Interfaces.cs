using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CardGame
{
    public interface ICard
    {
        string Name { get; }
        List<IEffect> Effects { get; }

        void Play(IPlayer owner, IPlayer opponent);
    }

    public interface IEffect
    {
        void Apply(IPlayer owner, IPlayer opponent);
    }

    public interface IPlayer
    {
        void TakeDamage(int amount);
        void Heal(int amount);
        void Summon(Creature creature);
        void BuffFirstCreature(int attackBonus, int healthBonus);
    }
}
