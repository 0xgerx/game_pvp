using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace game_pvp
{
    public class Player : Character
    {
        public int HealAmount { get; set; }
        public int SpecialMultiplier { get; set; }
        public bool SpecialUsed { get; private set; }

        public Player(string name, int maxHp, int minDmg, int maxDmg, int healAmount, int specialMultiplier)
            : base(name, maxHp, minDmg, maxDmg)
        {
            HealAmount = healAmount;
            SpecialMultiplier = specialMultiplier;
        }

        public int UseSpecial(int baseDamage)
        {
            if (SpecialUsed) return 0;
            SpecialUsed = true;
            return baseDamage * SpecialMultiplier;
        }
    }
}
