using Stadsgaraget.Vehicles;

namespace Stadsgaraget.UI;

/// <summary>
/// Läser in och kontrollerar det användaren skriver, så att programmet aldrig kraschar
/// på felaktig inmatning. Frågar igen tills svaret är giltigt.
/// </summary>
public static class ConsoleInput
{
    private const int MinRegistrationLength = 2;
    private const int MaxRegistrationLength = 10;

    public static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            string input = ReadLine(prompt);
            if (int.TryParse(input, out int number) && number >= min && number <= max)
            {
                return number;
            }

            Console.WriteLine($"Ogiltigt val. Skriv ett heltal mellan {min} och {max}.");
        }
    }

    public static string ReadRegistrationNumber(string prompt)
    {
        while (true)
        {
            string normalized = Vehicle.NormalizeRegistrationNumber(ReadLine(prompt));
            bool validLength = normalized.Length >= MinRegistrationLength && normalized.Length <= MaxRegistrationLength;

            if (validLength && normalized.All(char.IsLetterOrDigit))
            {
                return normalized;
            }

            Console.WriteLine($"Ogiltigt registreringsnummer. Använd {MinRegistrationLength}–{MaxRegistrationLength} bokstäver eller siffror.");
        }
    }

    private static string ReadLine(string prompt)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();

        // null betyder att inmatningen har tagit slut (t.ex. Ctrl+Z / Ctrl+D) – avsluta snyggt.
        if (input is null)
        {
            Console.WriteLine();
            Console.WriteLine("Inmatningen avslutades. Hej då!");
            Environment.Exit(0);
        }

        return input.Trim();
    }
}
