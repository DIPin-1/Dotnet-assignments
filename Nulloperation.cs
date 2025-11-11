using System;

public class NullOperations
{
    public void Nullchecking()
    {

        string? username = null;


        string ternaryResult = (username == null) ? "Username is not available" : username;
        Console.WriteLine(ternaryResult);


        string coalescingResult = username ?? "Username is not available";
        Console.WriteLine(coalescingResult);


        username ??= "Dipin Karkki";
        Console.WriteLine("Updated username: " + username);
    }
}