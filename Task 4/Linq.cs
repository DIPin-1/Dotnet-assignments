using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleApp5
{
    internal class Linq
    {
        // 1. Square numbers
        public static List<int> SquareNumbers(List<int> numbers)
            => numbers.Select(n => n * n).ToList();

        // 2. Filter premium books (price > 1000)
        public class Book
        {
            public string Title { get; set; }
            public double Price { get; set; }
        }

        public static List<string> GetPremiumBookTitles(List<Book> books)
            => books.Where(b => b.Price > 1000)
                    .Select(b => b.Title)
                    .ToList();

        // 3. Sort student names alphabetically
        public class Student
        {
            public string Name { get; set; }
        }

        public static List<string> GetSortedStudentNames(List<Student> students)
            => students.OrderBy(s => s.Name)
                       .Select(s => s.Name)
                       .ToList();
    }
}
using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleApp5
{
    internal class Linq
    {
        // 1. Square numbers
        public static List<int> SquareNumbers(List<int> numbers)
            => numbers.Select(n => n * n).ToList();

        // 2. Filter premium books (price > 1000)
        public class Book
        {
            public string Title { get; set; }
            public double Price { get; set; }
        }

        public static List<string> GetPremiumBookTitles(List<Book> books)
            => books.Where(b => b.Price > 1000)
                    .Select(b => b.Title)
                    .ToList();

        // 3. Sort student names alphabetically
        public class Student
        {
            public string Name { get; set; }
        }

        public static List<string> GetSortedStudentNames(List<Student> students)
            => students.OrderBy(s => s.Name)
                       .Select(s => s.Name)
                       .ToList();
    }
}
