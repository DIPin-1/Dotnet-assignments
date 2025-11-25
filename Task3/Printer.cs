using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3
{
    internal class Printer
    {
        public void Print(string message)
        {
            Console.WriteLine($"Printing string: {message}");
        }

        public void Print(int number)
        {
            Console.WriteLine($"Printing number: {number}");
        }

        public void Print(string message, int count)
        {
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"{i + 1}. {message}");
            }
        }
    }
}
