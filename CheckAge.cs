using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class CheckAge
    {
        public class AgeCheck
        {
            public static void CheckAge(int age)
            {
                if (age < 13)
                {
                    Console.WriteLine("Child");
                }
                else if (age >= 13 && age <= 19)
                {
                    Console.WriteLine("Teenager");
                }
                else
                {
                    Console.WriteLine("Adult");
                }
            }
        }

    }
}