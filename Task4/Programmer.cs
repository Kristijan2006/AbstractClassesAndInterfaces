namespace Task4
{
    class Programmer : Employee
    {
        private double hourlyRate;
        private int hoursWorked;

        public Programmer(string name, int id, double hourlyRate, int hoursWorked)
            : base(name, id)
        {
            this.hourlyRate = hourlyRate;
            this.hoursWorked = hoursWorked;
        }

        public override double CalculateSalary()
        {
            return hourlyRate * hoursWorked;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine("Programmer Information");
            Console.WriteLine("Name: " + name);
            Console.WriteLine("ID: " + id);
            Console.WriteLine("Salary: " + CalculateSalary());
        }
    }
}