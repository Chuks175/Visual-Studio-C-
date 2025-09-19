using System;
using System.Collections.Generic;

namespace GradeBook
{
    class Program
    {

        static void Main(string[] args)
        {
            double grade;
            var book = new Book();
           book.AddGrade(86.9);
           book.AddGrade(98.9);
            

           List<double> grades = new List<double>() { 21.59, 25.67, 55.2, 34.5 };
           grades.AddGrade(23.4);
              
            var value = 0.0; 
            foreach (double grade in grades)
            {
              value += grade;
            }
            value /= grades.Count;

            System.Console.WriteLine($"The average is equals to :{value:N2}");

            //Console.WriteLine(grades.Length);
          
            


           
          
           
        }

           
    }
}
 //------------------------------------------------------------------------------------

// 
//

  
