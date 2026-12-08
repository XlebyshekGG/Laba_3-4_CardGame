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
        // Проверяет, что урон уменьшает текущее здоровье существа
        [TestMethod]
        public void TakeDamageTest()
        {
            Creature creature = new Creature("Рыцарь", 3, 5);
            creature.TakeDamage(2);
            Assert.AreEqual(3, creature.Health);
        }

        // Проверяет, что существо с нулевым здоровьем считается погибшим
        [TestMethod]
        public void LethalDamageTest()
        {
            Creature creature = new Creature("Гоблин", 2, 3);
            creature.TakeDamage(5);
            Assert.AreEqual(0, creature.Health);
            Assert.IsFalse(creature.IsAlive());
        }

        // Проверяет, что лечение восстанавливает здоровье до максимума
        [TestMethod]
        public void HealTest()
        {
            Creature creature = new Creature("Рыцарь", 3, 5);
            creature.TakeDamage(2);
            creature.Heal(10);
            Assert.AreEqual(5, creature.Health);
        }

        // Проверяет, что усиление повышает атаку и оба значения здоровья
        [TestMethod]
        public void BuffTest()
        {
            Creature creature = new Creature("Гоблин", 2, 3);
            creature.Buff(2, 1);

            Assert.AreEqual(4, creature.Attack);
            Assert.AreEqual(4, creature.Health);
            Assert.AreEqual(4, creature.MaxHealth);
        }

        // Проверяет, что флаг атаки устанавливается и сбрасывается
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

        // Проверяет исключение при отрицательном уроне
        [TestMethod]
        public void NegativeDamageThrowsTest()
        {
            Creature creature = new Creature("Рыцарь", 3, 5);

            Assert.ThrowsException<ArgumentOutOfRangeException>(() => creature.TakeDamage(-1));
        }

        // Проверяет, что нельзя создать существо с нулевым здоровьем или отрицательной атакой
        [TestMethod]
        public void InvalidStatsThrowTest()
        {
            Assert.ThrowsException<ArgumentException>(() => new Creature("Пустое", 2, 0));
            Assert.ThrowsException<ArgumentException>(() => new Creature("Пустое", -1, 3));
        }
    }
}
