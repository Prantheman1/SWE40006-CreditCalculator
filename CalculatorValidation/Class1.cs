using System;

namespace CalculatorValidation
{
    public class Validation
    {
        public static bool IsValidOperation(int choice)
        {
            return choice >= 1 && choice <= 4;
        }

        public static bool CanDivide(double divisor)
        {
            return divisor != 0;
        }
    }
}