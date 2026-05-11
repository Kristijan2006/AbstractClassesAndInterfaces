namespace Task4
{
    class Manager : Employee
    {
        private double monthlySalary;
        private double bonus;

        public Manager(string name, int id, double monthlySalary, double bonus)
            : base(name, id)
        {
            this.monthlySalary = monthlySalary;
            this.bonus = bonus;
        }

        public override double CalculateSalary()
        {
            return monthlySalary + bonus;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine("Manager Information");
            Console.WriteLine("Name: " + name);
            Console.WriteLine("ID: " + id);
            Console.WriteLine("Salary: " + CalculateSalary());
        }
    }
}
    