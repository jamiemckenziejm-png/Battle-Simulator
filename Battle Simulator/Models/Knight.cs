using System.Runtime.Serialization;

namespace Battle_Simulator
{
    [DataContract]
    public class Knight : Character
    {
        /// <summary>
        /// Polymorphic override: restores health up to MaxHealth instead of dealing direct damage.
        /// </summary>
        public override string UseSpecialAbility(Character target)
        {
            int dmg = Attack(target, 8);
            return $"{Name} used Shield Bash on {target.Name}, dealing {dmg} damage!";
        }
    }
}