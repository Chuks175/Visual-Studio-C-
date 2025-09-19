// See https://aka.ms/new-console-template for more information
Task_1.Initialize.Main();
Prime.Prime_Value();
Loop.loop();
Task4.Array();

namespace Task_1
{
    class Initialize
    {
        public static void Main()
        {
            string name = "John Doe";
            int age = 25;
            bool isAdmin = true;

            System.Console.WriteLine("My Name is " + name + " I'm " + age + " yrs old and My Admin Status is "
                + isAdmin + " at Bincom.");
        }
    }
}

class Prime
{
    public static int Prime_Value()
    {
        System.Console.WriteLine("Enter your value of b: ");
        int ? b;
        b = int.Parse(System.Console.ReadLine());

        var value = b % 2;

        if (value == 0)
        {
            System.Console.WriteLine($"Value of {b} is an Even number");
        }
        else        
        {
            Console.WriteLine($"Value of {b} is an Odd number");
        }
        Console.WriteLine("");
            return 0;
    }

}

class Loop
{
    public static int loop()
    {
        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine($"All values of i: {i}");
        }
        return 0;
    }
}

class Task4
{
    public static int Array()
    {

        int[] even = { 2, 4, 6, 8, 10};

        //for (int i = even[0]; i <= even.Length; i =+ even[0])
        //{
        //    System.Console.WriteLine($"Sum of Arrays: {i}");
        //} 

            foreach (int num in even)
            {
                System.Console.WriteLine(num);
            } 

        //System.Console.WriteLine("");
       
        return 0;
    }
}

