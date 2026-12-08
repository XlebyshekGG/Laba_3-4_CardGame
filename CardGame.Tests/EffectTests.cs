using CardGame;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CardGame.Tests
{
    [TestClass]
    public class EffectTests
    {
        // Проверяет, что эффект наносит 3 урона противнику
        [TestMethod]
        public void DamageEffectTest()
        {
            FakePlayer owner = new FakePlayer();
            FakePlayer opponent = new FakePlayer();

            DamageEffect effect = new DamageEffect(3);
            effect.Apply(owner, opponent);

            Assert.AreEqual(3, opponent.DamageTaken);
            Assert.AreEqual(0, owner.DamageTaken);
        }

        // Проверяет, что эффект лечит владельца карты на 3 единицы
        [TestMethod]
        public void HealEffectTest()
        {
            FakePlayer owner = new FakePlayer();
            FakePlayer opponent = new FakePlayer();

            HealEffect effect = new HealEffect(3);
            effect.Apply(owner, opponent);

            Assert.AreEqual(3, owner.Healed);
            Assert.AreEqual(0, opponent.Healed);
        }

        // Проверяет, что усиление прибавляет гоблину атаку и здоровье
        [TestMethod]
        public void BuffEffectTest()
        {
            FakePlayer owner = new FakePlayer();
            FakePlayer opponent = new FakePlayer();
            owner.Summon(new Creature("Гоблин", 2, 3));

            BuffEffect effect = new BuffEffect(2, 1);
            effect.Apply(owner, opponent);

            Assert.AreEqual(4, owner.Creatures[0].Attack);
            Assert.AreEqual(4, owner.Creatures[0].Health);
        }

        // Проверяет, что эффект усиления оставляет пустой стол пустым
        [TestMethod]
        public void BuffEffectOnEmptyBoardTest()
        {
            FakePlayer owner = new FakePlayer();
            FakePlayer opponent = new FakePlayer();

            BuffEffect effect = new BuffEffect(2, 1);
            effect.Apply(owner, opponent);

            Assert.AreEqual(0, owner.Creatures.Count);
        }

        // Проверяет, что призыв добавляет владельцу рыцаря с заданными характеристиками
        [TestMethod]
        public void SummonEffectTest()
        {
            FakePlayer owner = new FakePlayer();
            FakePlayer opponent = new FakePlayer();

            SummonEffect effect = new SummonEffect("Рыцарь", 3, 5);
            effect.Apply(owner, opponent);

            Assert.AreEqual(1, owner.Creatures.Count);
            Assert.AreEqual("Рыцарь", owner.Creatures[0].Name);
            Assert.AreEqual(3, owner.Creatures[0].Attack);
            Assert.AreEqual(5, owner.Creatures[0].Health);
        }

        // Проверяет, что два призыва создают отдельных существ с независимым здоровьем
        [TestMethod]
        public void TwoSummonsCreateDifferentCreaturesTest()
        {
            FakePlayer owner = new FakePlayer();
            FakePlayer opponent = new FakePlayer();

            SummonEffect effect = new SummonEffect("Гоблин", 2, 3);
            effect.Apply(owner, opponent);
            effect.Apply(owner, opponent);

            Assert.AreEqual(2, owner.Creatures.Count);
            Assert.AreNotSame(owner.Creatures[0], owner.Creatures[1]);

            owner.Creatures[0].TakeDamage(1);
            Assert.AreEqual(3, owner.Creatures[1].Health);
        }
    }
    // Записывает вызовы эффектов для проверки без запуска партии
    internal class FakePlayer : IPlayer
    {
        public int DamageTaken { get; private set; }
        public int Healed { get; private set; }
        public List<Creature> Creatures { get; } = new List<Creature>();

        public void TakeDamage(int amount)
        {
            DamageTaken += amount;
        }

        public void Heal(int amount)
        {
            Healed += amount;
        }

        public void Summon(Creature creature)
        {
            Creatures.Add(creature);
        }

        public void BuffFirstCreature(int attackBonus, int healthBonus)
        {
            if (Creatures.Count > 0)
            {
                Creatures[0].Buff(attackBonus, healthBonus);
            }
        }
    }
}
