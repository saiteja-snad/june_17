using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.snad_basics
{
    internal class prime
    {
        public static void Run()
        {

            for (int i = 1; i < 10; i++)
            {
                int c = 0;
                for (int j = 1; j < 10; j++)
                {
                    if (i % j == 0)
                    {
                        c++;
                    }

                }

                if (c == 2)
                {
                    Console.WriteLine(i + " ");
                }
            }
        }
    }
}