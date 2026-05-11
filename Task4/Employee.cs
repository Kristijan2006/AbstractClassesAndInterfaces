namespace Task4
{
    abstract class Employee
    {
        protected string name;
        protected int id;

        public Employee(string name, int id)
        {
            this.name = name;
            this.id = id;
        }   
        public abstract double CalculateSalary();

        public abstract void DisplayInfo();
    }
}
