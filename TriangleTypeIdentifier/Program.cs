Console.WriteLine("Triangle Type Identifier");
Console.WriteLine("-----------------------");

Console.WriteLine("Enter the lengths of the three sides of the triangle:");

// Get three sides from user
if (double.TryParse(GetUserInput("Side 1: "), out double side1) &&
    double.TryParse(GetUserInput("Side 2: "), out double side2) &&
    double.TryParse(GetUserInput("Side 3: "), out double side3))
{
    // Check if sides form a valid triangle
    if (IsValidTriangle(side1, side2, side3))
    {
        string triangleType = DetermineTriangleType(side1, side2, side3);
        Console.WriteLine($"\nThis is a {triangleType} triangle.");
    }
    else
    {
        Console.WriteLine("\nThese sides do not form a valid triangle.");
    }
}
else
{
    Console.WriteLine("\nError: Please enter valid numbers for all sides.");
}

Console.WriteLine("\nPress any key to exit...");
Console.ReadKey();

// Helper method to get user input with prompt
static string GetUserInput(string prompt)
{
    Console.Write(prompt);
    return Console.ReadLine() ?? string.Empty;
}

// Helper method to validate triangle
static bool IsValidTriangle(double a, double b, double c)
{
    return a + b > c && a + c > b && b + c > a;
}

// Helper method to determine triangle type
static string DetermineTriangleType(double a, double b, double c)
{
    if (a == b && b == c)
        return "equilateral";
    
    if (a == b || a == c || b == c)
        return "isosceles";
    
    return "scalene";
}
