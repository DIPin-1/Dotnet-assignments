using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task2;

namespace Task4
{
    internal class Car : Vehicle
    {
        public override void StartEngine()
        {
            Console.WriteLine("Car engine started with key ignition");
        }

        public override void StopEngine()
        {
            Console.WriteLine("Car engine stopped by turning off the key");
        }
    }
}
