using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Security.AccessControl;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    //public delegate int Arithmetic(int x, int y);
    //public delegate void MessageDelegate(string message);

    internal class Program
    {
        static void Main()
        {
            int[] Num = { 52, 8, 4, 7, 5, 84, 97, 94, 1 };

            var q = from x in Num select x;
            var q1 = Num.Select(x => x.ToString()).OrderBy(x=>x);
            var qs = Num.OrderByDescending(x => x);

            foreach (var item in qs)
            {
                Console.WriteLine(item);
            }

            int result = Num.Max();
            Console.WriteLine("Maximum = " + result);

            int result1 = Num.Min();
            Console.WriteLine("Minimum = " + result1);

            double Sum = Num.Sum();
            Console.WriteLine("Sum = " + Sum);

            double j = 0;
            foreach (double item in Num)
            {
                j = item + j;
            }
            Console.WriteLine("Sum of Loop = " + j);

            int Count = Num.Count();
            Console.WriteLine("Count = " + Count);

            double Avg = Num.Average();
            Console.WriteLine("AVG = " + Avg);



        }

    }
  
}

//int[] Num = { 52, 8, 4, 7, 5, 84, 97, 94, 1 };

//int result = Num.Max();
//Console.WriteLine("Maximum = " + result);

//int result1 = Num.Min();
//Console.WriteLine("Minimum = " + result1);

//double Sum = Num.Sum();
//Console.WriteLine("Sum = " + Sum);

//double j = 0;
//foreach (double item in Num)
//{
//    j = item + j;
//}
//Console.WriteLine("Sum of Loop = " + j);

//int Count = Num.Count();
//Console.WriteLine("Count = " + Count);

//double Avg = Num.Average();
//Console.WriteLine("AVG = " + Avg);


