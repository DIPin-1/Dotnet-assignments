namespace Task3
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("\n=== Task 3: Polymorphism ===");

            // Method Overloading
            Printer printer = new Printer();
            printer.Print("Hello World");
            printer.Print(42);
            printer.Print("Repeat", 3);
            Console.WriteLine();

            // Create objects of derived classes
            NepaliTeacher nepaliTeacher = new NepaliTeacher("Ram Prasad");
            EnglishTeacher englishTeacher = new EnglishTeacher("John Smith");

            Console.WriteLine("===  NepaliTeacher ===");
            nepaliTeacher.Teaching();     // Overridden method
            nepaliTeacher.SalaryInfo();   // Final method from base class

            Console.WriteLine("\n===  EnglishTeacher ===");
            englishTeacher.Teaching();    // Uses base class implementation
            englishTeacher.SalaryInfo();  // Final method from base class

            Console.ReadKey();

        }
    }
}