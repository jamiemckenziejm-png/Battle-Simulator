using System;
using System.Runtime.Serialization;

namespace Battle_Simulator
{
    [DataContract]
    public class Mage : Character
    {
        /// <summary>
        /// Polymorphic override: restores health up to MaxHealth instead of dealing direct damage.
        /// </summary>
        public override string UseSpecialAbility(Character target)
        {
            int previousHealth = Health;
            Health = Math.Min(MaxHealth, Health + 12);
            int healed = Health - previousHealth;
            return $"{Name} cast Heal and restored {healed} HP (Current HP: {Health}/{MaxHealth})!";
        }
    }
}