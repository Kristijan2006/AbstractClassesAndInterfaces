namespace Task2

{ 
class Triangle : IShape
{
    private double baseLength;
    private double height;

    public Triangle(double baseLength, double height)
    {
        this.baseLength = baseLength;
        this.height = height;
    }

    public double GetArea()
    {
        return (baseLength * height) / 2;
    }
}
    }
