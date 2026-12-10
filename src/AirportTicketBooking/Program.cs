using System.Text;
using AirportTicketBooking.Services;
using AirportTicketBooking.Storage;
using AirportTicketBooking.UI;

Console.OutputEncoding = Encoding.UTF8;

var dataDirectory = Environment.GetEnvironmentVariable("AIRPORT_DATA_DIR")
                    ?? Path.Combine(AppContext.BaseDirectory, "Data");

// first run: there is no data folder yet, so start with the sample flights, passengers and bookings
if (!Directory.Exists(dataDirectory))
{
    Directory.CreateDirectory(dataDirectory);

    string startDataFolder = Path.Combine(AppContext.BaseDirectory, "SampleData", "StartData");
    foreach (string file in Directory.GetFiles(startDataFolder))
    {
        File.Copy(file, Path.Combine(dataDirectory, Path.GetFileName(file)));
    }
}

var flightRepository = new FlightRepository(Path.Combine(dataDirectory, "flights.csv"));
var bookingRepository = new BookingRepository(Path.Combine(dataDirectory, "bookings.csv"));
var passengerRepository = new PassengerRepository(Path.Combine(dataDirectory, "passengers.csv"));

var flightService = new FlightService(flightRepository);
var bookingService = new BookingService(bookingRepository, flightRepository, passengerRepository);
var passengerService = new PassengerService(passengerRepository);
var importService = new FlightImportService(flightRepository);

var passengerMenu = new PassengerMenu(passengerService, flightService, bookingService);
var managerMenu = new ManagerMenu(flightService, bookingService, importService);

// 3. main menu
Console.WriteLine("Airport Ticket Booking System");
ConsoleOutput.Info($"Data folder: {dataDirectory}");

try
{
    while (true)
    {
        ConsoleOutput.Title("Main menu");
        Console.WriteLine("  1) I am a passenger");
        Console.WriteLine("  2) I am a manager");
        Console.WriteLine("  0) Exit");

        var choice = ConsoleInput.ReadNumber("Choose an option", 0, 2);
        if (choice == 0)
        {
            break;
        }

        if (choice == 1)
        {
            await passengerMenu.RunAsync();
        }
        else
        {
            await managerMenu.RunAsync();
        }
    }
}
catch (InputClosedException)
{
    // no more input, just exit
}
catch (InvalidDataException exception)
{
    // a data file has wrong data in it (maybe someone edited it by hand)
    ConsoleOutput.Error(exception.Message);
}
catch (IOException exception)
{
    // could not open a data file (maybe another program is using it)
    ConsoleOutput.Error($"A data file could not be read or written: {exception.Message}");
}

Console.WriteLine("Goodbye!");
