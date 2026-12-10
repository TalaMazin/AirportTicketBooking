using AirportTicketBooking.Models;

namespace AirportTicketBooking.Storage;

// saves the flights in flights.csv, one flight per line
public sealed class FlightRepository(string filePath) : CsvRepository<Flight>(filePath)
{
    public override string Header
    {
        get
        {
            return "FlightNumber,DepartureCountry,DestinationCountry,DepartureDate,DepartureAirport,ArrivalAirport,EconomyPrice,BusinessPrice,FirstClassPrice";
        }
    }

    protected override string GetId(Flight flight)
    {
        return flight.FlightNumber;
    }

    // flight object -> line of text
    protected override string ToLine(Flight flight)
    {
        return string.Join(",", flight.FlightNumber, flight.DepartureCountry, flight.DestinationCountry,
            CsvFormat.FormatDate(flight.DepartureDate), flight.DepartureAirport, flight.ArrivalAirport,
            CsvFormat.FormatPrice(flight.EconomyPrice), CsvFormat.FormatPrice(flight.BusinessPrice),
            CsvFormat.FormatPrice(flight.FirstClassPrice));
    }

    // line of text -> flight object (the values are in the same order as the header)
    protected override Flight FromValues(string[] values)
    {
        return new Flight
        {
            FlightNumber = values[0],
            DepartureCountry = values[1],
            DestinationCountry = values[2],
            DepartureDate = CsvFormat.ParseDate(values[3]),
            DepartureAirport = values[4],
            ArrivalAirport = values[5],
            EconomyPrice = CsvFormat.ParsePrice(values[6]),
            BusinessPrice = CsvFormat.ParseOptionalPrice(values[7]),
            FirstClassPrice = CsvFormat.ParseOptionalPrice(values[8]),
        };
    }
}
