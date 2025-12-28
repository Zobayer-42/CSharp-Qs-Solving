using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter Your Marks : ");
            int marks = Convert.ToInt32(Console.ReadLine());
            string grade;
            if (marks >= 0 && marks <= 100)
            {
                if (marks >= 80)
                {
                    grade = "A+";
                }
                else if (marks >= 70)
                {
                    grade = "A";
                }
                else if (marks >= 60)
                {
                    grade = "A-";
                }
                else if (marks >= 50)
                {
                    grade = "B";
                }
                else if (marks >= 40)
                {
                    grade = "C";
                }
                else if (marks >= 33)
                {
                    grade = "D";
                }
                else
                {
                    grade = "Faill";
                }
                Console.WriteLine($"Your Result is : {grade}");
            }
            else 
            {
                Console.WriteLine("Invalid Marks !!");
            }

        }
    }
}
//Console.Write("Enter Your Markes : ");
//int markes = Convert.ToInt32(Console.ReadLine());
//String grate;

//if (markes > 0 && markes <= 100)
//{
//    if (markes >= 80)

//        grate = "A+";

//    else if (markes >= 70)

//        grate = "A";

//    else if (markes >= 60)

//        grate = "A-";

//    else if (markes >= 50)

//        grate = "B";

//    else if (markes >= 40)

//        grate = "C";

//    else if (markes >= 33)

//        grate = "D";

//    else

//        grate = "Faill";

//    Console.WriteLine($"You'r Result Is : {grate}");

//}
//else
//{
//    Console.WriteLine("Invalid Markrs ");
//}

