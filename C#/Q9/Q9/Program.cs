using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter 1st Number : ");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter 2nd Number : ");
            int b = Convert.ToInt32(Console.ReadLine());

            int Add(int x, int y)
            {
                return x + y;
            }
            int result = Add(a, b);
            Console.WriteLine($"Sum Of {a} and {b} = {result}");
        }
    }
}
//static void Main()
//{
//    Console.Write("Enter 1st Number : ");
//    int a = Convert.ToInt32(Console.ReadLine());
//    Console.Write("Enter 2nd Number : ");
//    int b = Convert.ToInt32(Console.ReadLine());


//    int Add(int x, int y)
//    {
//        return x + y;
//    }

//    int result = Add(a, b); 
//    Console.WriteLine($"Sum of {a} and {b} = {result}");
//}


//static void Main(string[] args)
//{
//    Console.Write("Enter 1st Number : ");
//    int Fnum = Convert.ToInt32(Console.ReadLine());
//    Console.Write("Enter 2nd Number : ");
//    int Snum = Convert.ToInt32(Console.ReadLine());

//    int Add(int x, int y)
//    {
//        return x + y;
//    }
//    int result = Add(Fnum, Snum);
//    Console.WriteLine($"Sum of {Fnum} and {Snum} = {result} ");
//}