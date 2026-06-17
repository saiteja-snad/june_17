using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.snad_basics
{
    internal class EvenorOdd
    {
        public static void Run()
        {
            for (int i = 0; i < 10; i++)
            {
                if (i % 2 == 0)
                {
                    Console.WriteLine("even="+i);
                }
                else
                {
                    Console.WriteLine("odd="+i);
                }
            }
        }
    }
}