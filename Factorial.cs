using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.snad_basics
{
    internal class Factorial
    {
        public static void Run()
        {
            int f = 1;
            int n=Convert.ToInt32(Console.ReadLine());
            for (int i = 1; i <= n; i++)
            {
                f *= i;
            }
            Console .WriteLine(f);
        }
    }
}
