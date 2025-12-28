using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q11
{
    class Math
    {
        public int Add(int a, int b)
        {
            return a + b;
        }
        public double Add(double a, double b)
        {
            return a + b;
        }
        public string Add(string FName, string Lname)
        {
            return FName + Lname;
        }
        internal class Program
        {
            static void Main(string[] args)
            {
                Math a = new Math();
                Console.WriteLine(a.Add(5, 5));
                Console.WriteLine(a.Add(5.20, 4));
                Console.WriteLine(a.Add("Zobayer", "Hossen"));
            }
        }
    }
}
