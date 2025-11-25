using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task2;

namespace Task4
{
    internal class Bike : Vehicle
    {
        public override void StartEngine()
        {
            Console.WriteLine("Bike engine started with kick start");
        }

        public override void StopEngine()
        {
            Console.WriteLine("Bike engine stopped by turning the key to off position");
        }
    }
}
