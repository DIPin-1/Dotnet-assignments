using System;

namespace ExceptionHandlingDemo
{
    public class ExceptionHandlingApp
    {
        // Program 1: Convert string to integer with exception handling
        public static void ConvertToInteger()
        {
            Console.WriteLine("=== Program 1: Number Conversion ===");
            Console.Write("Enter a number: ");
            string input = Console.ReadLine();

            try
            {
                int number = int.Parse(input);
                Console.WriteLine($"Successfully converted to integer: {number}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid number format");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Invalid number format");
            }
            finally
            {
                Console.WriteLine("Program Executed");
            }

            Console.WriteLine();
        }

        // Program 2: Password validation with custom exception
        public static void ValidatePassword()
        {
            Console.WriteLine("=== Program 2: Password Validation ===");
            Console.Write("Enter a password: ");
            string password = Console.ReadLine();

            try
            {
                if (password.Length < 6)
                {
                    throw new ArgumentException("Password must be at least 6 characters.");
                }

                Console.WriteLine("Password satisfied the requirement");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }

            Console.WriteLine();
        }

        // Run both programs
        public static void RunAll()
        {
            ConvertToInteger();
            ValidatePassword();
        }
    }
}