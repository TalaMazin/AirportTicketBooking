using AirportTicketBooking.Models;
using AirportTicketBooking.Storage;

namespace AirportTicketBooking.Services;

public sealed class PassengerService(PassengerRepository passengers)
{
    public async Task<Passenger?> FindAsync(string passportNumber)
    {
        return await passengers.FindAsync(passportNumber);
    }

    public async Task<Passenger> RegisterAsync(string passportNumber, string fullName)
    {
        // save the passport in capital letters so "ab12345" and "AB12345" are the same
        string id = passportNumber.Trim().ToUpper();
        fullName = fullName.Trim();

        if (id.Length < 5)
            throw new AppException("Passport number must be at least 5 characters.");

        // commas are not allowed because they separate the values in the csv file
        if (id.Contains(',') || fullName.Contains(','))
            throw new AppException("Commas are not allowed.");

        if (fullName == "")
            throw new AppException("Full name is required.");

        if (await passengers.FindAsync(id) != null)
            throw new AppException($"A passenger with passport number {id} already exists.");

        var passenger = new Passenger(id, fullName);
        await passengers.AddAsync(passenger);
        return passenger;
    }
}
