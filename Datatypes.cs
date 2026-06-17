using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.snad_basics
{
    internal class Datatypes
    {
        public static void Run()
        {
           /* int a=Convert.ToInt32 (Console .ReadLine ());
            Console .WriteLine ("a="+a);
            long b = Convert.ToInt64(Console.ReadLine());
            Console.WriteLine("b=" + b);
            float c=Convert .ToSingle(Console.ReadLine());
            b =(long)c;
            Console.WriteLine("c="+c);
            Console.WriteLine("b=" + b);
            double d = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("d=" + d);
            bool e = Convert.ToBoolean(Console.ReadLine());
            Console.WriteLine("e=" + e);
            char f = Convert.ToChar(Console.ReadLine());
            Console.WriteLine("f=" + f);*/
           String g= Convert.ToString(Console.ReadLine());
            String t = g.ToUpperInvariant();
            String t1 = g.ToUpper();
            Console.WriteLine("g=" + t);
            Console.WriteLine("g=" + t1);
            DateTime dt = DateTime.Now;
            Console.WriteLine(dt);
            String h = Console.ReadLine();
            Console.WriteLine(h);
            
        }
    }
}
