using System;

namespace JobMultiplier.Core
{
    public static class FactorRules
    {
        public const int Neutral = 100;
        public const int Minimum = 25;
        public const int Maximum = 500;
        public const int Step = 5;

        public static int Normalize(int percent)
        {
            int stepped = (int)(Math.Floor((percent + Step / 2.0) / Step) * Step);
            if (stepped < Minimum)
            {
                return Minimum;
            }
            return stepped > Maximum ? Maximum : stepped;
        }
    }
}
