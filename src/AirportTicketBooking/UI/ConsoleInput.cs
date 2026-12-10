using AirportTicketBooking.Models;

namespace AirportTicketBooking.UI;

// thrown when there is no more input (like when the console is closed) so the app can stop
public sealed class InputClosedException() : Exception("Input was closed.");

// methods for reading input from the user
// they keep asking until the answer is valid
public static class ConsoleInput
{
    // returns null if the user left it empty
    public static string? ReadOptional(string prompt)
    {
        Console.Write(prompt + ": ");
        string? text = Console.ReadLine();

        if (text == null)
            throw new InputClosedException();

        if (text.Trim() == "")
            return null;

        return text.Trim();
    }

    public static string ReadRequired(string prompt)
    {
        while (true)
        {
            string? text = ReadOptional(prompt);
            if (text != null)
                return text;

            ConsoleOutput.Error("A value is required.");
        }
    }

    // used for menu choices
    public static int ReadNumber(string prompt, int min, int max)
    {
        while (true)
        {
            string text = ReadRequired(prompt);

            if (int.TryParse(text, out int number) && number >= min && number <= max)
                return number;

            ConsoleOutput.Error($"Enter a number from {min} to {max}.");
        }
    }

    public static decimal? ReadOptionalDecimal(string prompt)
    {
        while (true)
        {
            string? text = ReadOptional(prompt + " (blank = any)");
            if (text == null)
                return null;

            if (decimal.TryParse(text, out decimal number))
                return number;

            ConsoleOutput.Error($"'{text}' is not a number. Enter a number such as 250 or 199.99.");
        }
    }

    public static DateOnly? ReadOptionalDate(string prompt)
    {
        while (true)
        {
            string? text = ReadOptional(prompt + " (yyyy-MM-dd, blank = any)");
            if (text == null)
                return null;

            if (DateOnly.TryParseExact(text, "yyyy-MM-dd", out DateOnly date))
                return date;

            ConsoleOutput.Error($"'{text}' is not a date. Use the format yyyy-MM-dd, for example 2027-03-15.");
        }
    }

    // returns null if the user wants any class
    public static FlightClass? ReadOptionalClass()
    {
        Console.WriteLine("  1) Economy   2) Business   3) First Class");

        while (true)
        {
            string? text = ReadOptional("Class (blank = any)");
            if (text == null)
                return null;

            if (text == "1") return FlightClass.Economy;
            if (text == "2") return FlightClass.Business;
            if (text == "3") return FlightClass.FirstClass;

            ConsoleOutput.Error("Enter 1, 2 or 3.");
        }
    }

    public static bool Confirm(string question)
    {
        string answer = ReadRequired(question + " (y/n)").ToLower();
        return answer == "y" || answer == "yes";
    }
}
