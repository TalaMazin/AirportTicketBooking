using AirportTicketBooking.Models;
using AirportTicketBooking.Storage;
using AirportTicketBooking.Validation;

namespace AirportTicketBooking.Services;

public sealed record ImportError(int Line, string Field, string Message);

// imports flights from a csv file
// if there is any error nothing is saved, so the manager fixes the file and imports it again
// the methods return the list of errors (an empty list means the import worked)
public sealed class FlightImportService(FlightRepository flights)
{
    public async Task<List<ImportError>> ImportFileAsync(string path)
    {
        if (!File.Exists(path))
        {
            return new List<ImportError> { new ImportError(0, "File", $"File '{path}' was not found.") };
        }

        string[] lines = await File.ReadAllLinesAsync(path);
        return await ImportLinesAsync(lines);
    }

    public async Task<List<ImportError>> ImportLinesAsync(string[] lines)
    {
        // the file must have the same header as flights.csv
        if (lines.Length == 0 || lines[0].Trim() != flights.Header)
        {
            return new List<ImportError> { new ImportError(1, "Header", $"The first line must be: {flights.Header}") };
        }

        var errors = new List<ImportError>();
        var newFlights = new List<Flight>();
        var existingFlights = await flights.GetAllAsync();

        for (int i = 1; i < lines.Length; i++)
        {
            int lineNumber = i + 1; // i starts from 0 but lines in the file start from 1

            if (lines[i].Trim() == "")
                continue;

            var flight = ReadFlight(lines[i], lineNumber, errors);
            if (flight == null)
                continue; // couldn't read this line, the errors are already added

            foreach (var error in FlightValidator.Validate(flight))
            {
                errors.Add(new ImportError(lineNumber, error.Field, error.Message));
            }

            if (existingFlights.Any(f => f.FlightNumber == flight.FlightNumber))
            {
                errors.Add(new ImportError(lineNumber, "Flight Number", $"Flight {flight.FlightNumber} already exists in the system."));
            }

            if (newFlights.Any(f => f.FlightNumber == flight.FlightNumber))
            {
                errors.Add(new ImportError(lineNumber, "Flight Number", $"Flight {flight.FlightNumber} appears more than once in this file."));
            }

            newFlights.Add(flight);
        }

        if (errors.Count == 0)
        {
            await flights.AddManyAsync(newFlights);
        }

        return errors;
    }

    // reads one line into a Flight, returns null if a date or a price can't be read
    private static Flight? ReadFlight(string line, int lineNumber, List<ImportError> errors)
    {
        string[] values = line.Split(',');
        if (values.Length != 9)
        {
            errors.Add(new ImportError(lineNumber, "Line", $"Expected 9 values separated by commas, but found {values.Length}."));
            return null;
        }

        for (int i = 0; i < values.Length; i++)
        {
            values[i] = values[i].Trim();
        }

        int errorsBefore = errors.Count;

        DateTime departureDate = ReadDate(values[3], lineNumber, errors);
        decimal? economyPrice = ReadPrice(values[6], "Economy Price", lineNumber, errors);
        decimal? businessPrice = ReadPrice(values[7], "Business Price", lineNumber, errors);
        decimal? firstClassPrice = ReadPrice(values[8], "First Class Price", lineNumber, errors);

        if (errors.Count > errorsBefore)
            return null;

        return new Flight
        {
            FlightNumber = values[0],
            DepartureCountry = values[1],
            DestinationCountry = values[2],
            DepartureDate = departureDate,
            DepartureAirport = values[4],
            ArrivalAirport = values[5],
            EconomyPrice = economyPrice ?? 0, // 0 = empty, the validator will say it's required
            BusinessPrice = businessPrice,
            FirstClassPrice = firstClassPrice,
        };
    }

    private static DateTime ReadDate(string text, int lineNumber, List<ImportError> errors)
    {
        if (text == "")
            return default; // empty, the validator will say it's required

        if (!DateTime.TryParse(text, out DateTime date))
        {
            errors.Add(new ImportError(lineNumber, "Departure Date", $"'{text}' is not a date. Use the format {CsvFormat.DateFormat}."));
        }

        return date;
    }

    private static decimal? ReadPrice(string text, string fieldName, int lineNumber, List<ImportError> errors)
    {
        if (text == "")
            return null;

        if (!decimal.TryParse(text, out decimal price))
        {
            errors.Add(new ImportError(lineNumber, fieldName, $"'{text}' is not a number. Use a number like 250 or 199.99."));
            return null;
        }

        return price;
    }
}
