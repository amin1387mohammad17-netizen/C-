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
    internal class Program
    {
        public delegate void Sum(int sum);
        static void Main(string[] args)
        {
            Console.WriteLine("Please enter the target number");
            int target = Convert.ToInt32( Console.ReadLine());

            Number number = new Number(target);
            //ParameterizedThreadStart parameterizedThreadStart = new ParameterizedThreadStart(number.PrintNumbers);
            Thread T1 = new Thread(number.PrintNumbers);
            T1.Start(target);
        }
    
    }
        class Number
    {
        private int _target;
        public Number(int target)
        { 
            this._target = target; 
        }
        public void PrintNumbers(object target)
        {
            
            for (int i = 1; i <= _target; i++)
            {
                Console.WriteLine(i);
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