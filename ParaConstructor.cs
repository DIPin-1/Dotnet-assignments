using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace week_4
{

    public class ParaConstructor
    {
        public string playerName;
        public int level;
        public int health;

        // Made Default constructor
        public ParaConstructor()
        {
            Console.WriteLine("Default constructor has been called");
            playerName = "Not Assigned";
            level = 0;
            health = 0;
        }

        // Parameterized constructor
        public ParaConstructor(string playerName, int level, int health)
        {
            this.playerName = playerName;
            this.level = level;
            this.health = health;
        }

        // Method to print details
        public void PrintDetails()
        {
            Console.WriteLine("Name: " + playerName);
            Console.WriteLine("Level: " + level);
            Console.WriteLine("Health: " + health);
        }
    }

}