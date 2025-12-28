using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q14
{
    using System;

    class Program
    {
        static void Main()
        {
            int i = 1;
            while (i <= 3) Console.WriteLine("While Loop : " + i++);

            i = 1;
            do { Console.WriteLine("Do-While Loop: " + i++); } while (i <= 3);

            for (i = 1; i <= 3; i++) Console.WriteLine("For Loop: " + i);
        }
    }

}
