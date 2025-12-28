using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter your name : ");
            string name = Console.ReadLine();
            Console.Write("Enter your age : ");
            int age = Convert.ToInt32(Console.ReadLine());
            Console.Write("Hight : ");
            double hight = Convert.ToDouble(Console.ReadLine());
            Console.Write("Weight : ");
            float weight = Convert.ToSingle(Console.ReadLine()); 
            Console.Write("Grade : ");
            char grade = Convert.ToChar(Console.ReadLine());
            Console.Write("Is Student (True or False) : ");
            bool student = Convert.ToBoolean(Console.ReadLine());
            Console.Write("Salary Expectation : ");
            decimal salary = Convert.ToDecimal(Console.ReadLine());

            Console.ReadLine();

            Console.WriteLine($"Your name is {name}. You are {age} year's old. Your Hight is {hight} inc and Your weight is {weight} kg." +
                $" Grade : {grade} and Is student : {student}. Your Salary Expecttation : {salary} taka ");
        }
    }   
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        //static void Main(string[] args)
        //{
        //    Console.Write("Enter Your Name : ");
        //    string name = Console.ReadLine();
        //    Console.Write("Enter Your Age : ");
        //    int age = Convert.ToInt32(Console.ReadLine());
        //    Console.Write("Enter Your Hight : ");
        //    double hight = Convert.ToDouble(Console.ReadLine());
        //    Console.Write("Enter Your Weight : ");
        //    float weight = Convert.ToSingle(Console.ReadLine());
        //    Console.Write("Is Student(True / False) : ");
        //    bool student = Convert.ToBoolean(Console.ReadLine());
        //    Console.Write("Enter Your Grate : ");
        //    char grate = Convert.ToChar(Console.ReadLine());
        //    Console.Write("Enter Your Monthly Costing : ");
        //    decimal costing = Convert.ToDecimal(Console.ReadLine());

        //    Console.ReadLine();


        //    Console.WriteLine($"You'r name Is {name}. You are {age} year's old. You'r hight is {hight} inc. You'r weight is {weight} kg." +
        //        $"Is student ({student}). You'r Grate is {grate} and you'r monthly costing is {costing} tk.");

        //}
    
}
