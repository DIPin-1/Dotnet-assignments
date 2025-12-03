using System;
using System.Drawing;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Task 1: Create a class named 'Rectangle' with private fields for length and breadth.
            var rect = new Rectangle.rectangle();

            rect.Length = 10;
            rect.breadthProperty = 5;

            Console.WriteLine(rect.showDetails());
            Console.ReadLine();


            //Task 2: 
            Calculate.Operation cal;

            cal = Calculate.Add;
            Console.WriteLine("Addition: " + cal(10, 5));

            cal = Calculate.Subtract;
            Console.WriteLine("Subtraction: " + cal(10, 5));

            // Discount delegate
            Calculate.DiscountStrategy discount;

            discount = Calculate.SeasonalDiscount;
            Console.WriteLine("Seasonal Discount on 1000: " + discount(1000));

            discount = Calculate.FestivalDiscount;
            Console.WriteLine("Festival Discount on 1000: " + discount(1000));

            discount = Calculate.NoDiscount;
            Console.WriteLine("No Discount on 1000: " + discount(1000));

            Console.ReadLine();


            //Task 2.1: Using Custom Delegates for Discount Strategies

            double price = 1000;

            Calculator.ShowAllDiscounts(price);
            Calculator.ShowLambdaDiscount(price);

            Console.ReadLine();

            //Task 3: Using Predicate and Func Delegates

            int[] nums = { 3, 6, 12, 20, 9, 1, 14 };

            Console.WriteLine("Even Numbers:");
            Calcu.ProcessNumbers(nums, n => n % 2 == 0);

            Console.WriteLine("Numbers > 10:");
            Calcu.ProcessNumbers(nums, n => n > 10);

            Console.WriteLine("Seasonal Discount: " +
                Calcu.CalculateFinalPrice(1000, Calcu.SeasonalDiscount));

            Console.WriteLine("Festival Discount: " +
                Calcu.CalculateFinalPrice(1000, Calcu.FestivalDiscount));

            Console.WriteLine("Lambda 30% Discount: " +
                Calcu.CalculateFinalPrice(1000, p => p * 0.7));

            Console.ReadLine();

            //Task 4: LINQ Operations

            Console.WriteLine("Squared Numbers: " +
               string.Join(", ", Linq.SquareNumbers(new List<int> { 1, 2, 3, 4, 5 })));

            Console.WriteLine("Premium Books: " +
                string.Join(", ", Linq.GetPremiumBookTitles(new List<Linq.Book>
                {
                    new() { Title = "Book A", Price = 500 },
                    new() { Title = "Book B", Price = 1500 },
                    new() { Title = "Book C", Price = 1200 }
                })));

            Console.WriteLine("Sorted Students: " +
                string.Join(", ", Linq.GetSortedStudentNames(new List<Linq.Student>
                {
                    new() { Name = "John" },
                    new() { Name = "Alice" },
                    new() { Name = "Bob" }
                })));



            //Task 5
            Task5.ProcessSales();
            Task5.ProcessApplicants();
            Task5.ProcessMusic();
            Task5.ProcessOtherLINQ();

            //Task 6
            Task6.ProcessBookings();

            //Task 6.1:
            Task6_1.ProcessBookings();

        }
    }
}
