using System;

namespace Calculate
{
   class Program
    {
         static void Main(string[] args)
        {
            Console.WriteLine("Enter Side A: ");
          var a = Convert.ToDouble(Console.ReadLine());
            
            Console.WriteLine("Enter Side B: ");
            var b = Convert.ToDouble(Console.ReadLine());
            
            var c = Math.Sqrt((a * a) + (b * b));
            Console.WriteLine("The Hypotenuse is: " + c);
            
        }
    }
}