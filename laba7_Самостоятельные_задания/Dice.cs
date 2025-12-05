using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba7_Самостоятельные_задания
{
    internal class Dice
    {
        private int _sides;
        public Dice(int sides = 6)
        {
            this._sides = sides;
        }
        public int Roll()
        {
            Random random = new Random();
            return random.Next(1, _sides + 1);
        }
        public string GetInfo()
        {
            return $"{_sides}-гранный кубик";
        }
    }
}
