using System.Runtime.Serialization;

namespace Battle_Simulator
{
    [DataContract]
    public class Assassin : Character
    {
        /// <summary>
        /// Polymorphic override: restores health up to MaxHealth instead of dealing direct damage.
        /// </summary>
        public override string UseSpecialAbility(Character target)
        {
            int dmg = Attack(target, 15);
            return $"{Name} used Shadow Strike on {target.Name}, dealing {dmg} damage!";
        }
    }
}