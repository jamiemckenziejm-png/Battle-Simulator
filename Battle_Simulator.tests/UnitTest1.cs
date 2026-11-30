using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Battle_Simulator;
using battle_simulator;

namespace Battle_Simulator.Tests
{
    [TestClass]
    public class BattleSimulatorTests
    {
        [TestMethod]
        public void Knight_specialAbility_dealsBonusDamage()
        {
            Character Knight = CharacterFactory.CreateCharacter("Knight", 1, "Sir Lancelot", 120, 20, 10);
            Character target = CharacterFactory.CreateCharacter("Knight", 2, "Dummy", 100, 10, 8);

            Knight.UseSpecialAbility(target);

            // (20 Attack + 8 shield bash bonus) - 8 target defense = 20 damage -> 100 - 20 = 80 HP remaining
            Assert.AreEqual(80, target.Health);
        }

        [TestMethod]
        public void Mage_specialAbility_HealsWithoutExceedingMaxHealth()
        {
            Character Mage = CharacterFactory.CreateCharacter("Mage", 3, "Merlin", 85, 25, 6);
            // Reduce Mage's health to simulate damage
            Mage.Health = 80; // Now Mage is missing 5 hp
            Character dummy = CharacterFactory.CreateCharacter("Knight", 4, "Dummy", 100, 10, 5);
            Mage.UseSpecialAbility(dummy);

            // Heal adds 12 health, but Mage's max health is 85, so it should not exceed that.
            Assert.AreEqual(85, Mage.Health);
        }

        [TestMethod]
        public void Character_Defend_HalvesIncomingDamage()
        {
            Character attacker = CharacterFactory.CreateCharacter("Knight", 5, "Attacker", 100, 20, 5);
            Character defender = CharacterFactory.CreateCharacter("Knight", 6, "Defender", 100, 15, 4);
            defender.IsDefending = true;

            int damageDealt = attacker.Attack(defender);

            // Raw damage: 20 - 4 = 16; halved while defending = 8
            Assert.AreEqual(8, damageDealt);
            Assert.AreEqual(92, defender.Health); // 100 - 8 = 92
            Assert.IsFalse(defender.IsDefending); // Defend should reset after one attack
        }

        [TestMethod]
        public void CharacterFactory_createsCorrectSubclassType()
        {
            Character archer = CharacterFactory.CreateCharacter("Archer", 7, "Robin", 95, 22, 8);

            Assert.IsInstanceOfType(archer, typeof(Archer));
            Assert.AreEqual("Robin", archer.Name);
        }

        [TestMethod]
        public void ManualBubbleSortByHealth_OrdersHighestToLowest()
        {
            List<Character> roster = new List<Character>
            {
                CharacterFactory.CreateCharacter("Assassin", 1, "Low HP", 80, 28, 5),
                CharacterFactory.CreateCharacter("Knight", 2, "High HP", 120, 20, 12),
                CharacterFactory.CreateCharacter("Archer", 3, "Mid HP", 95, 22, 8)
            };

            List<Character> sorted = CharacterService.ManualBubbleSortByHealth(roster);

            Assert.AreEqual("High HP", sorted[0].Name);
            Assert.AreEqual("Mid HP", sorted[1].Name);
            Assert.AreEqual("Low HP", sorted[2].Name);
        }
    }
}