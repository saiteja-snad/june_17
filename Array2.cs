using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.snad_Arrays
{
    internal class Array2
    {
        public static void Run()
        {
            int[] a = new int[5];

            for (int i = 0; i < a.Length; i++)
            {
                a[i] = Convert.ToInt32(Console.ReadLine());
            }
            int max = int.MinValue;
            int max2 = int.MinValue;
            int min=int.MaxValue;
            int min2 = int.MaxValue;
            for (int i = 0;i < a.Length; i++)
            {
                if (max < a[i])
                {
                    max2 = max;
                    max = a[i];
                }
                else if (a[i] > max2 && a[i] != max)
                {
                    max2= a[i];
                }
                if(min > a[i])
                {
                    min2 = min;
                    min=a[i];
                }
                else if(a[i]<min2 && a[i] != min)
                {
                    min2 = a[i];
                }
              
            }
            Console.Write("max="+max+"\n");
            Console.WriteLine("max2:"+max2);
            Console.WriteLine("min="+min);
            Console.WriteLine("min2=" + min2);
        }
    }
}
