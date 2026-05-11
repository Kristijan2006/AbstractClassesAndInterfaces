using Task4;

class Program
{
    static void Main(string[] args)
    {
        Manager manager = new Manager("Alice", 101, 5000, 1000);

        Programmer programmer = new Programmer("Bob", 102, 50, 160);

        manager.DisplayInfo();

        Console.WriteLine();

        programmer.DisplayInfo();
    }
}