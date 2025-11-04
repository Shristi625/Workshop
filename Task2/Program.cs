
class Circle
{
    // Declare a constant variable named PI
    public const double PI = 3.14;

    // Method to calculate area
    public static double CalculateArea(double radius)
    {
        return PI * radius * radius;
    }

    // Method to calculate perimeter
    public static double CalculatePerimeter(double radius)
    {
        return 2 * PI * radius;
    }
}


class program
{
    static void Main()
    {
        double radius = 5;


        Console.WriteLine($"Area of circle: {Circle.CalculateArea(radius)}");
        Console.WriteLine($"Perimeter of circle: {Circle.CalculatePerimeter(radius)}");
    }
}
