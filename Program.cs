using ExceptionHandlingDemo;
using System;
using System.Threading.Tasks;
using static ConsoleApp3.CheckAge;
using static ConsoleApp3.Dayscheck;

namespace ConsoleApp3
{
    class Program
    {
        static void Main(string[] args)
        {
            // Task 1: Calculator operations
            Calculator calc = new Calculator();
            Console.WriteLine("===== Calculator Operations =====");
            calc.Add(10, 5);
            calc.Subtract(10, 5);
            calc.Multiply(10, 5);
            calc.Divide(10, 5);
            calc.OddEvenFinder(10);
            calc.OddEvenFinder(7);

            // Task 2: Null checking
            Console.WriteLine("\n===== Null Checking =====");
            NullOperations nullOps = new NullOperations();
            nullOps.Nullchecking();

            // Task 3: Age check
            Console.WriteLine("\n===== Age Check =====");
            Console.Write("Enter your age: ");
            if (int.TryParse(Console.ReadLine(), out int age))
            {
                AgeCheck.CheckAge(age);
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a valid number for age.");
            }

            // Task 4: Day of week check
            Console.WriteLine("\n===== Day of the Week =====");
            Console.Write("Enter a number (1 to 7): ");
            if (int.TryParse(Console.ReadLine(), out int dayNumber))
            {
                if (dayNumber >= 1 && dayNumber <= 7)
                {
                    Checkdays daysChecker = new Checkdays();
                    daysChecker.PrintDaysOfWeek(dayNumber);
                }
                else
                {
                    Console.WriteLine("Invalid input. Number must be between 1 and 7.");
                }
            }
            else
            {
                Console.WriteLine("Invalid input. Must enter a number.");
            }

            // Task 5: Loop menu
            Task_5 task5 = new Task_5();
            bool continueLoop = true;
            while (continueLoop)
            {
                Console.WriteLine("\n===== TASK MENU =====");
                Console.WriteLine("1. Sum from 1 to N (for loop)");
                Console.WriteLine("2. Print numbers 1–20 (while loop)");
                Console.WriteLine("3. Sum of array elements (foreach loop)");
                Console.WriteLine("4. Continue to Exception Handling");
                Console.Write("Choose an option (1–4): ");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Invalid input. Please enter a number 1–4.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        task5.SumUsingForLoop();
                        break;
                    case 2:
                        task5.PrintNumbersWhileLoop();
                        break;
                    case 3:
                        task5.SumArrayUsingForeach();
                        break;
                    case 4:
                        continueLoop = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please enter a number 1–4.");
                        break;
                }
            }

            // Task 6: Exception Handling
            Console.WriteLine("\n===== Exception Handling Demonstration =====");
            Console.WriteLine("=============================================\n");

            ExceptionHandlingApp.RunAll();

            Console.WriteLine("\nAll tasks completed! Press any key to exit...");
            Console.ReadKey();
        }
    }
}