using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.snad_Arrays
{
    internal class Array1
    {
        public static void Run()
        {
            int[] marks = { 95, 90, 99, 86, 80, 77, 92, 70, 63, 91 };
            int sum = 0;
            for (int i = 0; i < marks.Length; i++)
            {
                sum += marks[i];
            }
            Console.WriteLine(sum);
        }

    }
}
