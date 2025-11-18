public class Player
{
    // Instance fields
    public string playerName;
    public int level;
    public int health;

    // Default constructor
    public Player()
    {
        Console.WriteLine(">>> Default constructor has been called.\n");
    }

    // Parameterized constructor
    public Player(string name, int lvl, int hp)
    {
        playerName = name;
        level = lvl;
        health = hp;
    }

    // Method to print details (⚠️ REQUIRED for your code to work)
    public void PrintDetails()
    {
        Console.WriteLine($"Name  : {playerName}");
        Console.WriteLine($"Level : {level}");
        Console.WriteLine($"Health: {health}\n");
    }
}