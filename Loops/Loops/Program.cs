// See https://aka.ms/new-console-template for more information
using System;

public class Limits 
{

    static int Main()
    {
        // Finding Limits Of Integers Data Types

        int max = int.MaxValue;
        int min = int.MinValue;
        Console.WriteLine($"The range of integer is {min} to {max}");

        int What = max + 3;
        Console.WriteLine($"An example of an overflow: {What}");

        int When = min + 2;
        Console.WriteLine($"An example of an overflow: {When}");

        // Finding Limits Of Double Data Types

        double max_1 = double.MaxValue;
        double min_1 = double.MinValue;
        Console.WriteLine($"The range of double is {min_1} to {max_1}");

        double third = 1.0 / 3.0;
        Console.WriteLine(third);

        

       return 0;

    }

    
    void WorkingwithDecimals() 
    {
        decimal max = decimal.MaxValue;
        decimal min = decimal.MinValue;

        Console.WriteLine($"The range of decimal is {min} to {max}");
    } 
}
