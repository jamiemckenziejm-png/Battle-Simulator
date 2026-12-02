using System;
using System.Runtime.Serialization;

namespace Battle_Simulator
{
    [DataContract]
    [KnownType(typeof(Knight))]
    [KnownType(typeof(Archer))]
    [KnownType(typeof(Mage))]
    [KnownType(typeof(Assassin))]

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

        public abstract string UseSpecialAbility(Character target);
    }
}