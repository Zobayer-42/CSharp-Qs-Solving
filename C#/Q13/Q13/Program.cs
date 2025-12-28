using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int x = 10;
            if (x > 10 && x / 0 > 1)
            {
                Console.WriteLine("And Operator");
            }
            if (x < 11 || x / 0 > 1)
            {
                Console.WriteLine("Or Oporator");
            }


        }
    }
}
