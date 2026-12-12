using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Customer customer1 = new Customer()
            {
                Id = 100,
                Name = "Test1",
                Salary = 1000,
                Type = "testType1",
            };
            Customer customer2 = new Customer()
            {
                Id = 200,
                Name = "Test2",
                Salary = 2000,
                Type = "testType2",

            };
            Customer customer3 = new Customer()
            {
                Id = 300,
                Name = "Test3",
                Salary = 3000,
                Type = "testType3",

            };
            Customer customer4 = new Customer()
            {
                Id = 400,
                Name = "Test4",
                Salary = 4000,
                Type = "testType4",

            };

            //List<Customer> list = new List<Customer>();
            //list.Add(customer1);
            //list.Add(customer2);

            //List<Customer> list2 = new List<Customer>();
            //list2.Add(customer3);
            //list2.Add(customer4);

            //list.AddRange(list2);
            //foreach (Customer item in list)
            //{
            //    Console.WriteLine("Id = {0} , Name = {1} , Salary = {2} , Type = {3}", item.Id, item.Name, item.Salary , item.Type);
            //}

            //List<Customer> customers = new List<Customer>();
            //customers.Add(customer1);
            //customers.Add(customer2);
            //customers.Add(customer3);
            //Customer c = customers[0];
            //foreach (Customer item in customers)
            //{
            //    Console.WriteLine("Id = {0} , Name = {1} , Salary = {2}" , item.Id , item.Name , item.Salary);
            //}

        }
        public class SortByName : IComparer<Customer>
        {
            public int Compare(Customer x, Customer y)
            {
                return x.Name.CompareTo(y.Name);
            }
        }
        public class Customer : IComparable<Customer>
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public int Salary { get; set; }
            public string Type { get; set; }
            public int CompareTo(Customer other)
            {
                return this.Salary.CompareTo(other.Salary);
            }
        }
        
        
    }
}
