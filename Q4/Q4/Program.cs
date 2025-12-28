using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.Write("Enter a number: ");
                int num = Convert.ToInt32(Console.ReadLine());

                int result = 100 / num;  
                Console.WriteLine($"Result = {result}");
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine("Error: Cannot divide by zero!");
            }
            catch (FormatException ex)
            {
                Console.WriteLine("Error: Invalid input, please enter a number!");
            }
            finally
            {
                Console.WriteLine("Execution completed.");
            }
        }
    }
}
