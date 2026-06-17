using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.snad_Arrays
{
    internal class Array3
    {
        public static void Run()
        {
            int[] a = { 1, 2, 3, 4, 5, 6, 7, 8 };
            int s = 0;
            int c = 0;
            float Avg = 0.0f;
            for (int i = 0; i < a.Length; i++)
            {
                s += a[i];
                c++;
            }
            Avg = (float)s / c;
            Console.WriteLine(s);
            Console.WriteLine(c);
            Console.WriteLine(Avg);
        }
    }
}
