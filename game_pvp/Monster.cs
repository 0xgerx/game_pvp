using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace game_pvp
{
    public class Monster : Character
    {
        public Monster(string name, int maxHp, int minDmg, int maxDmg)
            : base(name, maxHp, minDmg, maxDmg) { }
    }
}
