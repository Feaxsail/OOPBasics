using System;

namespace OOPBasics
{
    public class Dice
    {
        private int _sides;
        private static Random random = new Random();

        public Dice(int sides = 6)
        {
            this._sides = sides;
        }

        public int Roll()
        {
            return random.Next(1, _sides + 1);
        }
    }
}