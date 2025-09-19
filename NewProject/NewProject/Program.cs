using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NewProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string name = "John";
            int Age = 18;

            Console.WriteLine("Hello Jim");
            Console.WriteLine("Hi My Name is " + name);
            Console.WriteLine("And I'm " + Age + " years Old");

            ///Console.ReadLine("Your Name:");
        }

        static int Add() 
        {
            int a = 18;
            int b = 6;
            int c = a + b;

            Console.WriteLine(c);

            return c;
        }
    }
}
