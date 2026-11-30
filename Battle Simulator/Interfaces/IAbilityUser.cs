using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Battle_Simulator
{
    public interface IAbilityUser
    {
        string UseSpecialAbility(Character target);
    }
}
