using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace CardGame
{
    [JsonDerivedType(typeof(Card), "card")]
    public interface ICard
    {
        string Name { get; }
        List<IEffect> Effects { get; }

        void Play(IPlayer owner, IPlayer opponent);
    }

    [JsonDerivedType(typeof(DamageEffect), "damage")]
    [JsonDerivedType(typeof(HealEffect), "heal")]
    [JsonDerivedType(typeof(BuffEffect), "buff")]
    [JsonDerivedType(typeof(SummonEffect), "summon")]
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
