using Task2;

namespace Task2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create Car Object
            Car car = new Car();
            car.Brand = "Toyota";
            car.Speed = 120;
            car.Seats = 5;

            // Create Motorcycle Object
            Motorcycle moto = new Motorcycle();
            moto.Brand = "Yamaha";
            moto.Speed = 90;
            moto.HasCarrier = true;

            // Demonstrate base class methods (code reusability)
            Console.WriteLine("=== Car Details ===");
            car.Start();
            car.DisplayInfo();
            car.Stop();

            Console.WriteLine("\n=== Motorcycle Details ===");
            moto.Start();
            moto.DisplayInfo();
            moto.Stop();
        }
    }
}