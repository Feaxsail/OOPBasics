using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPBasics
{
    class Player
    {
        private int helath = 100;
        public void TakeDamage(int damage)
        {
            if (damage > 0)
            {
                helath -= damage;
                Console.WriteLine($"Персонаж получил урона:{damage}. Осталось здоровья: {helath}.");
            }
        }
        public int GetHealth()
        {
            return helath;
        }
    }
}
