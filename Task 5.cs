using System;

namespace ConsoleApp3
{
    internal class Task_5
    {
        // Task 1: Sum from 1 to N using for loop
        public void SumUsingForLoop()
        {
            Console.Write("\nEnter a number (N): ");
            if (!int.TryParse(Console.ReadLine(), out int N))
            {
                Console.WriteLine("Invalid input. Please enter a number.");
                return;
            }

            int sum = 0;
            for (int i = 1; i <= N; i++)
            {
                sum += i;
            }

            Console.WriteLine($"Sum from 1 to {N} = {sum}");
        }

        // Task 2: Printing numbers 1–20 using while loop
        public void PrintNumbersWhileLoop()
        {
            Console.WriteLine("\nNumbers from 1 to 20 (skip multiples of 4, stop at 15):");

            int i = 1;
            while (i <= 20)
            {
                if (i % 4 == 0)
                {
                    i++;
                    continue;
                }

                if (i == 15)
                {
                    break;
                }

                Console.WriteLine(i);
                i++;
            }
        }

        // Task 3: Sum of all elements in an array using foreach loop
        public void SumArrayUsingForeach()
        {
            Console.WriteLine("\nEnter number of elements in the array:");
            if (!int.TryParse(Console.ReadLine(), out int size) || size <= 0)
            {
                Console.WriteLine("Invalid array size.");
                return;
            }

            int[] numbers = new int[size];
            for (int i = 0; i < size; i++)
            {
                Console.Write($"Enter element {i + 1}: ");
                if (!int.TryParse(Console.ReadLine(), out numbers[i]))
                {
                    Console.WriteLine("Invalid input. Defaulting to 0.");
                    numbers[i] = 0;
                }
            }

            int sum = 0;
            foreach (int num in numbers)
            {
                sum += num;
            }

            Console.WriteLine($"Sum of all array elements = {sum}");
        }
    }
}