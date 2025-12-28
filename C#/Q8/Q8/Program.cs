using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Q8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
               string str = null;
                Console.WriteLine(str.Length);
            }
            catch(NullReferenceException ex)
            {
                Console.WriteLine("Catch NullReferenceException : " + ex.Message);
            }

            try
            {
                string abc = "ABCD";
                int num = int.Parse(abc);
            }
            catch(FormatException ex)
            {
                Console.WriteLine("Catch FormatException : " + ex.Message);
            }
            try
            {
                int Bignumber = int.MaxValue;
                checked
                {
                    int result = Bignumber + 1; 
                    Console.WriteLine(result);
                }
            }
            catch(OverflowException ex )
            {
                Console.WriteLine("Catch OverflowException : " + ex.Message);
            }
            try
            {
                string InvPath = "??;;";
                System.IO.Path.GetFullPath( InvPath );
            }
            catch(ArgumentException ex)
            {
                Console.WriteLine("Catch ArgumentException : " + ex.Message);
            }
            Console.ReadLine();
        }

    }
}
//    static void Main()
//    {

//        try
//        {
//            string str = null;
//            Console.WriteLine(str.Length);
//        }
//        catch (NullReferenceException)
//        {
//            Console.WriteLine("Caught NullReferenceException!");
//        }


//        try
//        {
//            Console.Write("Enter a number: ");
//            string input = Console.ReadLine();
//            int num = Convert.ToInt32(input);
//        }
//        catch (FormatException)
//        {
//            Console.WriteLine("Caught FormatException!");
//        }


//        try
//        {
//            checked
//            {
//                int max = int.MaxValue;
//                int result = max + 1;
//                Console.WriteLine(result);
//            }
//        }
//        catch (OverflowException)
//        {
//            Console.WriteLine("Caught OverflowException!");
//        }


//        try
//        {
//            PrintName("");
//        }
//        catch (ArgumentException)
//        {
//            Console.WriteLine("Caught ArgumentException!");
//        }


//        try
//        {
//            int a = 10, b = 0;
//            int c = a / b;
//        }
//        catch (DivideByZeroException)
//        {
//            Console.WriteLine("Caught DivideByZeroException!");
//        }


//        try
//        {
//            int[] arr = { 1, 2, 3 };
//            Console.WriteLine(arr[5]);
//        }
//        catch (IndexOutOfRangeException)
//        {
//            Console.WriteLine("Caught IndexOutOfRangeException!");
//        }


//        try
//        {
//            object obj = "Hello";
//            int x = (int)obj;
//        }
//        catch (InvalidCastException)
//        {
//            Console.WriteLine("Caught InvalidCastException!");
//        }


//        try
//        {
//            File.ReadAllText("nofile.txt");
//        }
//        catch (FileNotFoundException)
//        {
//            Console.WriteLine("Caught FileNotFoundException!");
//        }


//        try
//        {
//            var dict = new Dictionary<int, string>();
//            Console.WriteLine(dict[1]);
//        }
//        catch (KeyNotFoundException)
//        {
//            Console.WriteLine("Caught KeyNotFoundException!");
//        }


//        try
//        {
//            Print(null);
//        }
//        catch (ArgumentNullException)
//        {
//            Console.WriteLine("Caught ArgumentNullException!");
//        }

//        Console.WriteLine("\nAll exceptions handled step by step!");
//    }

//    static void PrintName(string name)
//    {
//        if (string.IsNullOrEmpty(name))
//            throw new ArgumentException("Name cannot be empty");
//        Console.WriteLine(name);
//    }

//    static void Print(string s)
//    {
//        if (s == null)
//            throw new ArgumentNullException("s is null");
//        Console.WriteLine(s);
//    }
