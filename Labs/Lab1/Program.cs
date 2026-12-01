using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        if (!TryReadSide("a", out double a) ||
            !TryReadSide("b", out double b) ||
            !TryReadSide("c", out double c))
        {
            Console.WriteLine("Please enter a valid number for each side.");
            return;
        }

        if (a <= 0 || b <= 0 || c <= 0)
        {
            Console.WriteLine("All sides must be positive.");
            return;
        }

        Triangle? triangle = Triangle.Create(a, b, c);
        if (triangle is null)
        {
            Console.WriteLine("These sides cannot form a triangle.");
            return;
        }

        PrintResult(triangle);
    }

    static void PrintResult(Triangle triangle)
    {
        double perimeter = triangle.CalculatePerimeter();
        double area = triangle.CalculateArea();

        if (!double.IsFinite(perimeter) || !double.IsFinite(area) || area <= 0)
        {
            Console.WriteLine("These lengths are outside the calculation range.");
            return;
        }

        Console.WriteLine($"Perimeter: {perimeter:G10}");
        Console.WriteLine($"Area: {area:G10}");
        Console.WriteLine($"Triangle type: {triangle.GetTriangleType()}");
    }

    static bool TryReadSide(string name, out double side)
    {
        Console.Write($"Enter side {name}: ");
        string input = (Console.ReadLine() ?? "").Replace(',', '.');

        return double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out side)
            && double.IsFinite(side);
    }
}

internal abstract class Triangle
{
    private readonly double shortest;
    private readonly double middle;
    private readonly double longest;

    protected Triangle(double shortest, double middle, double longest)
    {
        this.shortest = shortest;
        this.middle = middle;
        this.longest = longest;
    }

    public static Triangle? Create(double a, double b, double c)
    {
        double[] sides = { a, b, c };
        Array.Sort(sides);
        double shortest = sides[0];
        double middle = sides[1];
        double longest = sides[2];

        if (!double.IsFinite(shortest) || !double.IsFinite(longest) ||
            shortest <= longest - middle)
        {
            return null;
        }

        if (shortest == longest)
        {
            return new EquilateralTriangle(shortest);
        }

        if (shortest == middle || middle == longest)
        {
            return new IsoscelesTriangle(shortest, middle, longest);
        }

        return new ScaleneTriangle(shortest, middle, longest);
    }

    public double CalculatePerimeter()
    {
        return shortest + middle + longest;
    }

    public double CalculateArea()
    {
        double difference = longest - middle;
        double firstPair = Math.Sqrt(longest + (middle + shortest)) * Math.Sqrt(shortest - difference);
        double secondPair = Math.Sqrt(longest + (middle - shortest)) * Math.Sqrt(shortest + difference);
        return (firstPair / 4) * secondPair;
    }

    protected bool IsRightTriangle()
    {
        if (middle == longest)
        {
            return false;
        }

        double legRatio = shortest / longest;
        double expectedRatio = Math.Sqrt(((longest - middle) / longest) * (1 + middle / longest));
        const double relativeTolerance = 1e-10;
        return Math.Abs(legRatio - expectedRatio) <= relativeTolerance * expectedRatio;
    }

    public abstract string GetTriangleType();
}

internal sealed class EquilateralTriangle : Triangle
{
    internal EquilateralTriangle(double side) : base(side, side, side)
    {
    }

    public override string GetTriangleType()
    {
        return "Equilateral";
    }
}

internal sealed class IsoscelesTriangle : Triangle
{
    internal IsoscelesTriangle(double shortest, double middle, double longest)
        : base(shortest, middle, longest)
    {
    }

    public override string GetTriangleType()
    {
        return IsRightTriangle() ? "Right and isosceles" : "Isosceles";
    }
}

internal sealed class ScaleneTriangle : Triangle
{
    internal ScaleneTriangle(double shortest, double middle, double longest)
        : base(shortest, middle, longest)
    {
    }

    public override string GetTriangleType()
    {
        return IsRightTriangle() ? "Right" : "Scalene";
    }
}
