const double RegularPrice = 10.0;
const double DiscountedPrice = 7.0;

Console.WriteLine("Movie Ticket Price Calculator");
Console.WriteLine("---------------------------");

Console.Write("Enter your age: ");
if (int.TryParse(Console.ReadLine(), out int age))
{
    if (age >= 0)
    {
        double price = (age <= 12 || age >= 65) ? DiscountedPrice : RegularPrice;
        string message = (age <= 12) ? "Child discount applied!" :
                        (age >= 65) ? "Senior discount applied!" : "Regular price applied.";
        
        Console.WriteLine($"\n{message}");
        Console.WriteLine($"Ticket price: GHC{price:F2}");
    }
    else
    {
        Console.WriteLine("Error: Age cannot be negative.");
    }
}
else
{
    Console.WriteLine("Error: Please enter a valid age.");
}

Console.WriteLine("\nPress any key to exit...");
Console.ReadKey();
