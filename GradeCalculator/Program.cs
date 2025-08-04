Console.WriteLine("Grade Calculator");
Console.WriteLine("-----------------");

Console.Write("Enter numerical grade (0-100): ");
if (double.TryParse(Console.ReadLine(), out double grade))
{
    if (grade >= 0 && grade <= 100)
    {
        string letterGrade = grade >= 90 ? "A" :
                           grade >= 80 ? "B" :
                           grade >= 70 ? "C" :
                           grade >= 60 ? "D" : "F";
        
        Console.WriteLine($"Letter Grade: {letterGrade}");
    }
    else
    {
        Console.WriteLine("Error: Grade must be between 0 and 100.");
    }
}
else
{
    Console.WriteLine("Error: Please enter a valid number.");
}

Console.WriteLine("\nPress any key to exit...");
Console.ReadKey();
