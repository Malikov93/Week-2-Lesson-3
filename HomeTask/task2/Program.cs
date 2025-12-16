using System;

class Circle
{
    private double radius;
    private double PI = 3.14159;

    public Circle()
    {
        radius = 0.0;
    }

    public Circle(double radius)
    {
        this.radius = radius;
    }

    public void SetRadius(double radius)
    {
        this.radius = radius;
    }


    public double GetRadius()
    {
        return radius;
    }

    public double GetArea()
    {
        return PI * radius * radius;
    }

    public double GetDiameter()
    {
        return radius * 2;
    }

    public double GetCircumference()
    {
        return 2 * PI * radius;
    }
}

class Program
{
    static void Main()
    {
        Console.Write("Введите радиус круга: ");
        double r = Convert.ToDouble(Console.ReadLine());

        Circle circle = new Circle(r);

        Console.WriteLine("Радиус: " + circle.GetRadius());
        Console.WriteLine("Площадь: " + circle.GetArea());
        Console.WriteLine("Диаметр: " + circle.GetDiameter());
        Console.WriteLine("Длина окружности: " + circle.GetCircumference());
    }
}
