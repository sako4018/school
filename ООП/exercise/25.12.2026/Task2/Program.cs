using System;
using System.Collections.Generic;

namespace Task2
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Employee> employees = new List<Employee>();
            employees.Add(new Employee("Ivan", 1000));
            employees.Add(new Manager("Maria", 1500, 500));
            employees.Add(new Seller("Georgi", 900, 3000));

            double total = 0;

            foreach (Employee employee in employees)
            {
                employee.Print();
                total = total + employee.GetSalary();
            }

            Console.WriteLine("Total: " + total + " EUR");
        }
    }
}
