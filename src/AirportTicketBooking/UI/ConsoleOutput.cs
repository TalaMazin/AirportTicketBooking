using AirportTicketBooking.Models;
using AirportTicketBooking.Storage;

namespace AirportTicketBooking.UI;

// methods for printing to the screen
public static class ConsoleOutput
{
    public static void Title(string text)
    {
        Console.WriteLine();
        Console.WriteLine($"=== {text} ===");
    }

    public static void Success(string message)
    {
        WriteInColor(message, ConsoleColor.Green);
    }

    public static void Error(string message)
    {
        WriteInColor(message, ConsoleColor.Red);
    }

    public static void Info(string message)
    {
        WriteInColor(message, ConsoleColor.DarkGray);
    }

    // 2100 -> "2,100.00", and null (class not offered) -> "-"
    public static string Price(decimal? price)
    {
        if (price == null)
            return "-";

        return price.Value.ToString("#,0.00");
    }

    // each flight takes 2 lines: the route, then the prices
    public static void PrintFlights(List<Flight> flights)
    {
        foreach (var f in flights)
        {
            Console.WriteLine($"{f.FlightNumber}  {CsvFormat.FormatDate(f.DepartureDate)}  {Route(f)}");
            Console.WriteLine($"    Economy: {Price(f.EconomyPrice)} | Business: {Price(f.BusinessPrice)} | First Class: {Price(f.FirstClassPrice)}");
        }

        Info($"{flights.Count} flight(s) found.");
    }

    // showPassenger is true for the manager, who sees everyone's bookings
    public static void PrintBookings(List<BookingDetails> bookings, bool showPassenger)
    {
        foreach (var b in bookings)
        {
            Console.WriteLine($"{b.Booking.Id}  Flight {b.Flight.FlightNumber}  {CsvFormat.FormatDate(b.Flight.DepartureDate)}  {b.Booking.Class.ToDisplayName()}  {Price(b.Booking.Price)}");
            Console.WriteLine("    " + Route(b.Flight));

            if (showPassenger)
            {
                Console.WriteLine($"    Passenger: {b.Passenger.FullName} ({b.Passenger.Id})");
            }
        }

        Info($"{bookings.Count} booking(s) found.");
    }

    private static string Route(Flight f)
    {
        return $"{f.DepartureAirport}, {f.DepartureCountry} → {f.ArrivalAirport}, {f.DestinationCountry}";
    }

    private static void WriteInColor(string message, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(message);
        Console.ResetColor();
    }
}
