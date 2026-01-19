using MyMonkeyApp;

DisplayWelcome();
RunMonkeyPicker();

/// <summary>
/// Displays the welcome message for the application.
/// </summary>
static void DisplayWelcome()
{
    Console.Clear();
    Console.WriteLine("╔════════════════════════════════════════╗");
    Console.WriteLine("║   🐒 Random Monkey Picker!  🐒        ║");
    Console.WriteLine("╚════════════════════════════════════════╝");
    Console.WriteLine();
}

/// <summary>
/// Displays detailed information about a monkey with formatting.
/// </summary>
/// <param name="monkey">The monkey to display.</param>
static void DisplayMonkeyDetails(Monkey monkey)
{
    Console.WriteLine("════════════════════════════════════════");
    Console.WriteLine($"Name:           {monkey.Name}");
    Console.WriteLine($"Location:       {monkey.Location}");
    Console.WriteLine($"Population:     {monkey.Population:N0}");
    Console.WriteLine($"Details:        {monkey.Details}");
    Console.WriteLine($"Coordinates:    {FormatCoordinates(monkey.Latitude, monkey.Longitude)}");
    Console.WriteLine("════════════════════════════════════════");
    Console.WriteLine();
}

/// <summary>
/// Formats latitude and longitude coordinates into a readable string.
/// </summary>
/// <param name="latitude">The latitude coordinate.</param>
/// <param name="longitude">The longitude coordinate.</param>
/// <returns>A formatted coordinate string.</returns>
static string FormatCoordinates(double latitude, double longitude)
{
    var latDirection = latitude >= 0 ? "N" : "S";
    var lonDirection = longitude >= 0 ? "E" : "W";
    return $"{Math.Abs(latitude):F2}°{latDirection}, {Math.Abs(longitude):F2}°{lonDirection}";
}

/// <summary>
/// Runs the main monkey picker application loop.
/// </summary>
static void RunMonkeyPicker()
{
    var continueRunning = true;

    while (continueRunning)
    {
        var randomMonkey = MonkeyHelper.GetRandomMonkey();

        if (randomMonkey == null)
        {
            Console.WriteLine("❌ No monkeys available in the collection.");
            continueRunning = false;
            continue;
        }

        DisplayMonkeyDetails(randomMonkey);

        Console.Write("Press 'R' for another monkey, 'Q' to quit... ");
        var userInput = Console.ReadLine()?.ToUpper();

        switch (userInput)
        {
            case "R":
                Console.Clear();
                DisplayWelcome();
                break;

            case "Q":
                Console.WriteLine("\nGoodbye! 👋");
                continueRunning = false;
                break;

            default:
                Console.WriteLine("Invalid input. Please press 'R' or 'Q'.");
                break;
        }
    }
}
