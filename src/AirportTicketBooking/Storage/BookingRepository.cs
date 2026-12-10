using AirportTicketBooking.Models;

namespace AirportTicketBooking.Storage;
// this repository is responsible for storing and retrieving Booking objects from a CSV file
// filePath is in th class constructor because it is different for each repository 
// (FlightRepository, BookingRepository, PassengerRepository)
public sealed class BookingRepository(string filePath) : CsvRepository<Booking>(filePath)
{
    public override string Header
    {
        get
        {
            return "Id,FlightNumber,PassengerId,Class,Price,BookedAt";
        }
    } 
    protected override string GetId(Booking booking)
    { return booking.Id;} 

    // convert a booking object into a line of text to be saved in the CSV file
    protected override string ToLine(Booking booking)
    {
        return string.Join(",", booking.Id, booking.FlightNumber, booking.PassengerId,
        booking.Class, CsvFormat.FormatPrice(booking.Price), CsvFormat.FormatDate(booking.BookedAt));
    }
    // convert a line of text from the CSV file into a booking object
    protected override Booking FromValues(string[] values)
    { // we need to parse the flight class from a string to an enum value, 
    // and the price and date from strings to decimal and DateTime values
    // because the CSV file stores everything as text, but our Booking class has different 
    // types for these properties
        if (!Enum.TryParse<FlightClass>(values[3], out var flightClass))
        {
            throw new FormatException($"'{values[3]}' is not a flight class");
        }

        return new Booking
        {
            Id = values[0],
            FlightNumber = values[1],
            PassengerId = values[2],
            Class = flightClass,
            Price = CsvFormat.ParsePrice(values[4]),
            BookedAt = CsvFormat.ParseDate(values[5]),
        };
    }
}
