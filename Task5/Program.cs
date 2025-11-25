using Task5;
using 

namespace Task5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("\n=== Task 5: Complete OOP System ===");

            ElectronicsStore store = new ElectronicsStore();

            Laptop laptop = new Laptop("Dell", 999.99);
            Smartphone smartphone = new Smartphone("Samsung", 699.99);

            store.AddDevice(laptop);
            store.AddDevice(smartphone);

            store.ShowAllDeviceDetails();
        }
    }
}
