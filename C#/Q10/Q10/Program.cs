using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Q10
{
    class Student
    {
        public string name;
        public static int UniversityCode;
        public static int StudentId;

        public void PrintInfo()
        {
            Console.WriteLine($"Student Name : {name}\nStudent ID : {StudentId}\nUniversity Code : {UniversityCode}");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Student s1 = new Student();
            Console.Write("Enter Your Name : ");
             s1.name = Console.ReadLine();
            Console.Write("Enter Your Student ID : ");
            Student.StudentId = Convert.ToInt32(Console.ReadLine());
            Student.UniversityCode = 45002;
            
            Console.ReadLine();
            Console.WriteLine("Stident Info");
            s1.PrintInfo();
            Console.ReadLine();
        }
    }

    
}
class Student
{
    public string name;
    public static int universitycode;
    public void PrintInfo(int age)
    {
        Console.WriteLine($"Student Name  : {name}, Student Age  : {age}, UniversityCode: {universitycode}");
    }
}

class Program
{
    static void Main()
    {
        Student.universitycode = 1291505;

        Student s1 = new Student();
        Console.Write("Enter name for student 1 : ");
        s1.name = Console.ReadLine();
        Console.Write("Enter age for student 1 : ");
        int age1 = Convert.ToInt32(Console.ReadLine());
        s1.PrintInfo(age1);
    }
