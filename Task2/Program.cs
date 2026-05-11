using Task2;

class Program
{
    static void Main(string[] args)
    {
        Rectangle rect = new Rectangle(5, 4);
        Circle circle = new Circle(3);
        Triangle triangle = new Triangle(6, 4);

        Console.WriteLine("Rectangle Area: " + rect.GetArea());
        Console.WriteLine("Circle Area: " + circle.GetArea());
        Console.WriteLine("Triangle Area: " + triangle.GetArea());
    }
}