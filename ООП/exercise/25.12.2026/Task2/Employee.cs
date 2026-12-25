using System;

namespace Task2
{
    class Employee
    {
        public string Name;
        public double BaseSalary;

        public Employee(string name, double baseSalary)
        {
            Name = name;
            BaseSalary = baseSalary;
        }

        public virtual double GetSalary()
        {
            return BaseSalary;
        }

        public void Print()
        {
            Console.WriteLine(Name + ": " + GetSalary() + " EUR");
        }
    }
}
