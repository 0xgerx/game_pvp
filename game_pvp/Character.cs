using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace game_pvp
{
    public class Character
    {
        public string Name { get; set; }
        public int MaxHp { get; set; }
        public int Hp { get; set; }
        public int MinDmg { get; set; }
        public int MaxDmg { get; set; }
        public bool IsAlive => Hp > 0;

        public Character(string name, int maxHp, int minDmg, int maxDmg)
        {
            Name = name;
            MaxHp = maxHp;
            Hp = maxHp;
            MinDmg = minDmg;
            MaxDmg = maxDmg;
        }

        public int GetAttackDamage(System.Random rnd)
        {
            if (MaxDmg < MinDmg) MaxDmg = MinDmg;
            return rnd.Next(MinDmg, MaxDmg + 1);
        }

        public void TakeDamage(int dmg)
        {
            if (dmg < 0) dmg = 0;
            Hp -= dmg; if (Hp < 0) Hp = 0;
        }

        public void Heal(int amount)
        {
            if (amount <= 0) return;
            Hp += amount; if (Hp > MaxHp) Hp = MaxHp;
        }
    }
}
