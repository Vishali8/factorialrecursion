using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace factorialrecursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int x = 5;
            int result = factorial(x);
            Console.WriteLine(result);
            Console.ReadKey();
        }
        static int factorial(int number)
        {
            if (number == 1)
            {
                return 1;
            }
            else
            {
                return (number * factorial(number - 1));
            }
        }
    }
}
