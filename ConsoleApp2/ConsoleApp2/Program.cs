// See https://aka.ms/new-console-template for more information
using System;

namespace MathOperators
{
    class Math 
    {
        static void Main()
        {
            int v;
            v = 39;
            int a = 5, b = 6, c;
            float radius = 0.0F;

            //    using namespace first;
            //      int v = 40;

            // Addition Operation

            v += a;
            v++;
            c = v + b;
            Console.WriteLine($"This Is The Value of: {c}");

            // Subtraction Operation

            v--;
            v -= a;
            double x = v - c;
            x = System.Math.Abs(x);
            Console.WriteLine( "The Correct Answer is = {0} ", x);

            // Division & Mulitiplication Operations

            const int X = 2;
            const float Pi = 3.14f;
            float Circumference = 0.0F;
            decimal Result = 0.0m;

            Console.Write($"Value of Radius: ");
            radius = float.Parse(Console.ReadLine());
            radius = MathF.Abs(radius);

            Circumference = X * Pi * radius;

            Console.WriteLine($"Value Of Circumference = {Circumference}");

            float Results = Convert.ToSingle(Result);
            //float Results = (float) Result;
            Results = Circumference / radius;
            Console.WriteLine("Result = {0}", Results );

        }
        
    }
}
