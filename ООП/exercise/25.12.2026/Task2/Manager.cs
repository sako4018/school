namespace Task2
{
    class Manager : Employee
    {
        public double Bonus;

        public Manager(string name, double baseSalary, double bonus) : base(name, baseSalary)
        {
            Bonus = bonus;
        }

        public override double GetSalary()
        {
            return BaseSalary + Bonus;
        }
    }
}
