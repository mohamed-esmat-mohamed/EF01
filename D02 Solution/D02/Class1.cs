using System;
using System.Collections.Generic;
using System.Text;

namespace D02
{
    internal class Class1
    {
        public static void Main()


        {

            for (int i = 0; i <= 10; i++)
            {
                if (i % 2 != 0)continue;
                Console.Write(i);
            }
            Console.ReadKey();

        }
    }
}
