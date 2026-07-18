using System;
using AssertionToolkit.Examples;

class Program
{
    static void Main()
    {
        Console.WriteLine("AssertionToolkit demo\n");

        BasicAssertionsExample.Run();
        ApiAssertionsExample.Run();

        Console.WriteLine("\nDone.");
    }
}
