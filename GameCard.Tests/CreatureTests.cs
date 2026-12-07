using CardGame;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CardGame.Tests
{
    [TestClass]
    public class CreatureTests
    {
        [TestMethod]
        public void TakeDamageTest()
        {
            Creature creature = new Creature("Рыцарь", 3, 5);
            creature.TakeDamage(2);
            Assert.AreEqual(3, creature.Health);
        }

        [TestMethod]
        public void LethalDamageTest()
        {
            Creature creature = new Creature("Гоблин", 2, 3);
            creature.TakeDamage(5);
            Assert.AreEqual(0, creature.Health);
            Assert.IsFalse(creature.IsAlive());
        }

        [TestMethod]
        public void HealTest()
        {
            Creature creature = new Creature("Рыцарь", 3, 5);
            creature.TakeDamage(2);
            creature.Heal(10);
            Assert.AreEqual(5, creature.Health);
        }

        [TestMethod]
        public void BuffTest()
        {
            Creature creature = new Creature("Гоблин", 2, 3);
            creature.Buff(2, 1);

            Assert.AreEqual(4, creature.Attack);
            Assert.AreEqual(4, creature.Health);
            Assert.AreEqual(4, creature.MaxHealth);
        }

        [TestMethod]
        public void AttackFlagTest()
        {
            Creature creature = new Creature("Рыцарь", 3, 5);

            Assert.IsFalse(creature.HasAttacked);

            creature.MarkAttacked();
            Assert.IsTrue(creature.HasAttacked);

            creature.ResetAttack();
            Assert.IsFalse(creature.HasAttacked);
        }

        [TestMethod]
        public void NegativeDamageThrowsTest()
        {
            Creature creature = new Creature("Рыцарь", 3, 5);

            Assert.ThrowsException<ArgumentOutOfRangeException>(() => creature.TakeDamage(-1));
        }

        [TestMethod]
        public void InvalidStatsThrowTest()
        {
            Assert.ThrowsException<ArgumentException>(() => new Creature("Пустое", 2, 0));
            Assert.ThrowsException<ArgumentException>(() => new Creature("Пустое", -1, 3));
        }
    }
}
