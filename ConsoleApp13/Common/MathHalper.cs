using System;
using System.Collections.Generic;
using System.Text;

namespace Common
{
    public class MathHalper
    {
        public static bool isEven(int number)
        {
            return number % 2 == 0;
        }
        public static bool isOdd(int number)
        {
            return number % 2 != 0;
        }
    }
}
