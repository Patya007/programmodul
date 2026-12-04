using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISP
{
    public class Healer: IHealer
    {
        public string Heal()
        {
            return "Лекарь восстановил здоровье.";
        }
    }
}
