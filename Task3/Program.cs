using Task3;

public class Program
{
    static void Main(string[] args)
    {
        Circle circle = new Circle(3);

        Triangle triangle = new Triangle(6, 4, 5, 4);

        Console.WriteLine("Circle Area: " + circle.CalculateArea());
        Console.WriteLine("Circle Perimeter: " + circle.CalculatePerimeter());

        Console.WriteLine();

        Console.WriteLine("Triangle Area: " + triangle.CalculateArea());
        Console.WriteLine("Triangle Perimeter: " + triangle.CalculatePerimeter());
    }
}