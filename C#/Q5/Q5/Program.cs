using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int max = int.MaxValue;
            Console.WriteLine($"Max value : {max}");
            unchecked
            {
                int Result = int.MaxValue + 1;
                Console.WriteLine($"Unchecked Max Value : {Result}");
            }
        }

    }
}
//static void Main(string[] args)
//{
//    int max = int.MaxValue;
//    Console.WriteLine($"Max Value: {max}");

//    unchecked
//    {
//        int result = max + 1;
//        Console.WriteLine($"Result after overflow: {result}");
//    }
//}