using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q12
{
    public class ApplyMethod
    {
        public void Hello()
        {
            Console.WriteLine("Hello World!");
        }

        public void ScopeExample()
        {
            int number = 12;
            Console.WriteLine($"Number : {number}");
        }

        public void ParameterExample(string name)
        {
            Console.WriteLine($"Hello {name}");
        }

        public void OptionalParameter(string message = "Optional Massege")
        {
            Console.WriteLine(message);
        }

        public void NameArgument(string name, int age, string city)
        {
            Console.WriteLine($"Name: {name}, Age: {age}, City: {city}");
        }
    }
    public class Program
    {
        static void Main(string[] args)
        {
            ApplyMethod method = new ApplyMethod();
            method.Hello();
            method.ScopeExample();
            method.ParameterExample("Zobayer");
            method.OptionalParameter();
            method.NameArgument("Zobayer", 25, "Dhaka");
            Console.ReadLine();
        }
    }

}