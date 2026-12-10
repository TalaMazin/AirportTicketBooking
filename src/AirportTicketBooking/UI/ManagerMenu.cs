using AirportTicketBooking.Search;
using AirportTicketBooking.Services;
using AirportTicketBooking.Validation;

namespace AirportTicketBooking.UI;

public sealed class ManagerMenu(FlightService flights, BookingService bookings, FlightImportService importer)
{
    public async Task RunAsync()
    {
        while (true)
        {
            ConsoleOutput.Title("Manager");
            Console.WriteLine("  1) Filter bookings");
            Console.WriteLine("  2) Import flights from a CSV file");
            Console.WriteLine("  3) Show flight validation rules");
            Console.WriteLine("  4) View all flights");
            Console.WriteLine("  0) Back");

            var choice = ConsoleInput.ReadNumber("Choose an option", 0, 4);
            switch (choice)
            {
                case 0: return;
                case 1: await FilterBookingsAsync(); break;
                case 2: await ImportFlightsAsync(); break;
                case 3: ShowValidationRules(); break;
                case 4: ConsoleOutput.PrintFlights(await flights.GetAllAsync()); break;
            }
        }
    }

    private async Task FilterBookingsAsync()
    {
        ConsoleOutput.Title("Filter bookings");
        ConsoleOutput.Info("Leave a question blank to skip it.");

        var filter = new BookingFilter
        {
            FlightNumber = ConsoleInput.ReadOptional("Flight number (blank = any)"),
            Passenger = ConsoleInput.ReadOptional("Passenger passport number or name (blank = any)"),
            DepartureCountry = ConsoleInput.ReadOptional("Departure country (blank = any)"),
            DestinationCountry = ConsoleInput.ReadOptional("Destination country (blank = any)"),
            DepartureAirport = ConsoleInput.ReadOptional("Departure airport (blank = any)"),
            ArrivalAirport = ConsoleInput.ReadOptional("Arrival airport (blank = any)"),
            DepartureDate = ConsoleInput.ReadOptionalDate("Departure date"),
            Class = ConsoleInput.ReadOptionalClass(),
            MinPrice = ConsoleInput.ReadOptionalDecimal("Minimum price"),
            MaxPrice = ConsoleInput.ReadOptionalDecimal("Maximum price"),
        };

        var results = await bookings.FilterAsync(filter);
        Console.WriteLine();
        ConsoleOutput.PrintBookings(results, showPassenger: true);
    }

    private async Task ImportFlightsAsync()
    {
        ConsoleOutput.Title("Import flights");
        ConsoleOutput.Info("Sample files: SampleData/flights.csv and SampleData/flights-with-errors.csv");

        var path = ConsoleInput.ReadRequired("Path to the CSV file").Trim('"');

        // if the file is not found, try the folder where the app runs (for SampleData/flights.csv)
        if (!File.Exists(path))
        {
            path = Path.Combine(AppContext.BaseDirectory, path);
        }

        var errors = await importer.ImportFileAsync(path);

        if (errors.Count == 0)
        {
            ConsoleOutput.Success("The flights were imported.");
            return;
        }

        ConsoleOutput.Error($"The file has {errors.Count} error(s), so no flights were imported. Fix them and try again:");
        foreach (var error in errors)
        {
            Console.WriteLine($"  Line {error.Line}, {error.Field}: {error.Message}");
        }
    }

    // the rules come from the attributes in Flight.cs
    private static void ShowValidationRules()
    {
        ConsoleOutput.Title("Flight validation rules");

        foreach (string line in FlightValidator.DescribeRules())
        {
            Console.WriteLine(line);
        }

        Console.WriteLine("Also: Arrival Airport must differ from Departure Airport, and a higher class can't be cheaper than a lower one.");
    }
}
