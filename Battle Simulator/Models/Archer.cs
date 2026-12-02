using System.Runtime.Serialization;

namespace Battle_Simulator
{
    [DataContract]
    public class Archer : Character
    {
        /// <summary>
        /// Polymorphic override: restores health up to MaxHealth instead of dealing direct damage.
        /// </summary>
        public override string UseSpecialAbility(Character target)
        {
            int dmg = Attack(target, 10);
            return $"{Name} used Power Shot on {target.Name}, dealing {dmg} damage!";
        }
    }
}
