using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public delegate void Sum(int sum);
    internal class Program
    {
        public static void PrintNumbers(int sum)
        {
            Console.WriteLine("sum of numbers = " + sum);
        }
        
        static void Main(string[] args)
        {
            Console.WriteLine("Please enter the target number");
            int target = Convert.ToInt32( Console.ReadLine());

            Sum callback = new Sum(PrintNumbers);

            Number number = new Number(target , callback);
            //ParameterizedThreadStart parameterizedThreadStart = new ParameterizedThreadStart(number.PrintNumbers);
            Thread T1 = new Thread(new ThreadStart(number.PrintSumOfNumbers));
            T1.Start();
        }
    
    }
        class Number
    {
         int _target;
        Sum _sum1;
        public Number(int target , Sum sum)
        { 
            this._target = target;
            this._sum1 = sum;
        }
        public void PrintSumOfNumbers()
        {
            int sum = 0;
            for (int i = 1; i <= _target; i++)
            {
                sum = sum + i;
            }
            if (_sum1 != null)
            {
                _sum1(sum);
            }

        }
    }
}

//var therad1 = new Thread(Thread1);
//var therad2 = new Thread(Thread2);
//var therad3 = new Thread(Thread3);
//therad1.Start();
//therad2.Start();
//therad3.Start();

//public static void Thread1()
//{
//    for (int i = 0; i < 50; i++)
//    {
//        Console.WriteLine("Items1 = " + i);
//    }
//}
//public static void Thread2()
//{
//    for (int i = 0; i < 50; i++)
//    {
//        Console.WriteLine("Items2 = " +i);
//    }
//}
//public static void Thread3()
//{
//    for (int i = 0; i < 50; i++)
//    {
//        Console.WriteLine("Items3 = " + i);
//    }
//}