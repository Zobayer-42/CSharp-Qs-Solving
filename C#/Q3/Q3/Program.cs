using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Choose a Number (1 TO 3) : ");
            int choose = Convert.ToInt32(Console.ReadLine());

            switch (choose)
            {
                case 1:
                    Console.WriteLine("You Choose One");
                    break;
                case 2:
                    Console.WriteLine("You Choose Two");
                    break;
                case 3:
                    Console.WriteLine("You Choose Three");
                    break;
                default:
                    Console.WriteLine("Invalid Choose");
                    break;
            }
        }
    }
}
