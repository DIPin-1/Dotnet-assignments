namespace Task4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Car Object ===");
            Car car = new Car();
            car.Display();          // Calls inherited concrete method
            car.StartEngine();      // Calls overridden abstract method
            car.StopEngine();       // Calls overridden abstract method

            Console.WriteLine("\n=== Bike Object ===");
            Bike bike = new Bike();
            bike.Display();         // Calls inherited concrete method
            bike.StartEngine();     // Calls overridden abstract method
            bike.StopEngine();      // Calls overridden abstract method

            Console.WriteLine("\n=== Vehicle Reference ===");
            // base class reference
            Vehicle vehicle1 = new Car();
            Vehicle vehicle2 = new Bike();

            vehicle1.Display();
            vehicle1.StartEngine();
            vehicle1.StopEngine();

            Console.WriteLine();
            vehicle2.Display();
            vehicle2.StartEngine();
            vehicle2.StopEngine();
        }
    }
}