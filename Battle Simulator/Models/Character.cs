using System;
using System.Runtime.Serialization;

namespace Battle_Simulator
{
    [DataContract]
    [KnownType(typeof(Knight))]
    [KnownType(typeof(Archer))]
    [KnownType(typeof(Mage))]
    [KnownType(typeof(Assassin))]

    /// <summary>
    /// Abstract base class representing a playable or enemy character.
    /// Implements IAbilityUser to enforce special ability behaviour across all subclasses.
    /// </summary>
    public abstract class Character : IAbilityUser
    {
        [DataMember] public int Id { get; set; }
        [DataMember] public string Name { get; set; }
        [DataMember] public int Health { get; set; }
        [DataMember] public string Type { get; set; }
        [DataMember] public int MaxHealth { get; set; }
        [DataMember] public int AttackPower { get; set; }
        [DataMember] public int Defence { get; set; }

        public bool IsDefending { get; set; }

        /// <summary>
        /// Performs a standard attack on the target character, factoring in bonus damage and the target's defending status.
        /// </summary>
        public virtual int Attack(Character target) => Attack(target, 0);
        public virtual int Attack(Character target, int bonusDamage)
        {
            int damage = Math.Max(1, (AttackPower + bonusDamage) - target.Defence);
            if (target.IsDefending)
            {
                damage = Math.Max(1, damage / 2);
                target.IsDefending = false; // Reset defending state after attack
            }
            target.Health = Math.Max(0, target.Health - damage);
            return damage;
        }

        // Must be overridden by subclasses to provide unique special ability implementations
        public abstract string UseSpecialAbility(Character target);
    }
}