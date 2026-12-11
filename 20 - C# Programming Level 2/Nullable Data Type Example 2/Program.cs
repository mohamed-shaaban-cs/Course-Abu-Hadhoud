using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

    public  class Program
    {

        static void Procedure1( string Name, Nullable <int> Age ,Nullable<double> Salary)
        {

            Console.WriteLine("\nName is :" + Name);

            if (Age.HasValue )
            {
                Console.WriteLine("Age is :" + Age.ToString());
            }
            else
            {
                Console.WriteLine("Age is Null");
            }

        if (Salary.HasValue)
        {
            Console.WriteLine("Salary is : " + Salary.ToString());
        }
        else
        {
            Console.WriteLine("Salary is Null");
        }

        }

    static void Procedure2(string Name, int? Age, double? Salary)
    {

        Console.WriteLine("\nName is :" + Name);

        if (Age.HasValue)
        {
            Console.WriteLine("Age is :" + Age.ToString());
        }
        else
        {
            Console.WriteLine("Age is Null");
        }

        if (Salary.HasValue)
        {
            Console.WriteLine("Salary is :" + Salary.ToString());
        }
        else
        {
            Console.WriteLine("Salary is Null");
        }

    }


        static void Main(string[] args)
        {

            Procedure1("Mohammed Shaaban", null, null);
            Procedure1("Ali Ahmed", 35, 50000.0);

            Procedure2("Mohammed Shaaban", null, null);
            Procedure2("Ali Ahmed", 35, 50000.0);

            Console.ReadKey();

        }
    }

