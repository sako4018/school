namespace Task2
{
    class Seller : Employee
    {
        public double Sales;

        public Seller(string name, double baseSalary, double sales) : base(name, baseSalary)
        {
            Sales = sales;
        }

        public override double GetSalary()
        {
            return BaseSalary + Sales * 0.1;
        }
    }
}
