using System.Runtime.Serialization;

namespace Battle_Simulator
{
    [DataContract]
    public class Knight : Character
    {
        public override string UseSpecialAbility(Character target)
        {
            int dmg = Attack(target, 8);
            return $"{Name} used Shield Bash on {target.Name}, dealing {dmg} damage!";
        }
    }
}