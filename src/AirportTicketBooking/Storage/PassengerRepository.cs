using AirportTicketBooking.Models;

namespace AirportTicketBooking.Storage;

// saves the passengers in passengers.csv, example line: AB12345,Lina Haddad
public sealed class PassengerRepository(string filePath) : CsvRepository<Passenger>(filePath)
{
    public override string Header
    {
        get
        {
            return "Id,FullName";
        }
    }

    protected override string GetId(Passenger passenger)
    {
        return passenger.Id;
    }

    protected override string ToLine(Passenger passenger)
    {
        return passenger.Id + "," + passenger.FullName;
    }

    protected override Passenger FromValues(string[] values)
    {
        return new Passenger(values[0], values[1]);
    }
}
