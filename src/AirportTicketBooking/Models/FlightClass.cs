namespace AirportTicketBooking.Models;

public enum FlightClass // enum is used to represent a set of named constants.
{
    Economy = 1,
    Business = 2,
    FirstClass = 3,
}

public static class FlightClassExtensions // to provide a method to get the display name of the flight class
{
    // FlightClass.Business.ToDisplayName();
    public static string ToDisplayName(this FlightClass flightClass) // "this" keyword is used to define an extension method, which allows adding new methods to existing types without modifying them.
    {
        switch (flightClass)
        {
            case FlightClass.Economy: return "Economy";
            case FlightClass.Business: return "Business";
            case FlightClass.FirstClass: return "First Class";
            default: throw new ArgumentOutOfRangeException(nameof(flightClass), flightClass, "not a valid flight class");
        }
    }
}
