// See https://aka.ms/new-console-template for more information
using System;
MyNamespace.Loops.NestedLoop();


int d = 20;

IfLoop();

void IfLoop() 
{
    int a = 10;
    int b = 4;

    if (a + b > 15) 
    {
        Console.WriteLine("The Answer is greater than 15.");
    }

    else 
    {
        Console.WriteLine("The Answer is less than 15.");
    }


}

AndLogic();

int AndLogic()
{
    int a = 10;
    int b = 4;
    int c = 14;

    if ((a + b + c > 15) && ( a + b == c))
    {
        Console.WriteLine("The Answer is greater than compared");
        Console.WriteLine("The Answer is Equal to c: " +  c);

    }
    else 
    {
        Console.WriteLine("The Answer is Less Than the comparand");
        Console.WriteLine($"The Answer is not Equal to c:" + c);

    }

    return 0;
}

OrLogic();

void OrLogic() 
{
    //int d = 20;
    int a = 10;
    int b = 4;
    int c = 14;

    if ((a + b +  c > d) || (c - b == a))  
    {
        Console.WriteLine($"The value of the conditions is less than: {d}");
        Console.WriteLine("Value of " + "comparison " + "is " +  a);
    }

    else 
    {
        Console.WriteLine($"The value of the conditions is greater than: {d}");
        Console.WriteLine(" Value of "  +  "  comparison  "  +  " is not" + a);
    }
}


Loops.WhileLoop();
Loops.DoLoop();
Loops.ForLoop();

class Loops 
{
    //WhileLoop();

    public static void WhileLoop()
    {
        int counter = 0;

        while (counter < 10) 
        {
            counter++;
            Console.WriteLine($"The value of counter is: {counter} \n");
        }

    }

    public static int DoLoop() 
    {
        int counter = 0;

        do
        {
            counter++;
            Console.WriteLine($"The Value of counter: {counter} \n");
        }

        while (counter <= 10);

        return 0;
         
    }


    public static void ForLoop() 
    {
        int metric;

        for (metric = 0; metric <= 10; metric++) 
        {
            Console.WriteLine($"The Value of Metric is: {metric}");
        }
    }
}


namespace MyNamespace 
{
    class Loops 
    {
        public static int NestedLoop() 
        {
            int rows;
            char columns;

            for (rows = 0; rows < 10; rows++)
            {
                for ( columns = 'a'; columns < 'k'; columns++) 
                {
                    Console.WriteLine($"The cell rows & columns are: {rows} , {columns} ");
                }
            }

            return 0;
        }
    }
}