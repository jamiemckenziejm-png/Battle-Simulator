using System.Runtime.Serialization;

namespace Battle_Simulator
{
    [DataContract]
    public class Assassin : Character
    {
        public override string UseSpecialAbility(Character target)
        {
            int dmg = Attack(target, 15);
            return $"{Name} used Shadow Strike on {target.Name}, dealing {dmg} damage!";
        }
    }
}