using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OCP
{
    internal class Battle
    {
        public int CalculateDamage(Weapon weapon)
        {
            return weapon.GetDamage();
        }
    }
}
