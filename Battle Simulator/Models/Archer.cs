using System.Runtime.Serialization;

namespace Battle_Simulator
{
    [DataContract]
    public class Archer : Character
    {
        public override string UseSpecialAbility(Character target)
        {
            int dmg = Attack(target, 10);
            return $"{Name} used Power Shot on {target.Name}, dealing {dmg} damage!";
        }
    }
}
