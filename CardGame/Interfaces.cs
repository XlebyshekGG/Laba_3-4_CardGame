using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace CardGame
{
    // Метка типа в JSON помогает восстановить Card там, где объявлен ICard
    [JsonDerivedType(typeof(Card), "card")]
    public interface ICard
    {
        string Name { get; }
        List<IEffect> Effects { get; }

        void Play(IPlayer owner, IPlayer opponent);
    }

    // По метке типа JSON различает эффекты внутри списка List<IEffect>.
    [JsonDerivedType(typeof(DamageEffect), "damage")]
    [JsonDerivedType(typeof(HealEffect), "heal")]
    [JsonDerivedType(typeof(BuffEffect), "buff")]
    [JsonDerivedType(typeof(SummonEffect), "summon")]
    public interface IEffect
    {
        void Apply(IPlayer owner, IPlayer opponent);
    }

    // Эффектам доступны только эти операции над игроком
    public interface IPlayer
    {
        void TakeDamage(int amount);
        void Heal(int amount);
        void Summon(Creature creature);
        void BuffFirstCreature(int attackBonus, int healthBonus);
    }
}
