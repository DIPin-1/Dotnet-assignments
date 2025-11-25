using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3
{
    public class Teacher
    {
        // Property for Name
        public string Name { get; set; }

        // Constructor (optional, for easier object creation)
        public Teacher(string name)
        {
            Name = name;
        }

        // Virtual method that can be overridden
        public virtual void Teaching()
        {
            Console.WriteLine("Teacher teaches in English");
        }

        // Final method - cannot be overridden in derived classes
        public void SalaryInfo()
        {
            Console.WriteLine($"Teacher {Name} receives a standard government salary.");
        }
    }

}
