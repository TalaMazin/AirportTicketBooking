using AirportTicketBooking.Models;
using AirportTicketBooking.Search;
using AirportTicketBooking.Storage;

namespace AirportTicketBooking.Services;

public sealed class FlightService(FlightRepository flights)
{
    public async Task<List<Flight>> GetAllAsync()
    {
        var allFlights = await flights.GetAllAsync();
        return allFlights.OrderBy(f => f.DepartureDate).ToList();
    }

    // search only the flights that didn't leave yet
    public async Task<List<Flight>> SearchAsync(FlightSearchCriteria criteria)
    {
        var allFlights = await flights.GetAllAsync();
        return allFlights.Where(f => !f.HasDeparted(DateTime.Now)).Matching(criteria).ToList();
    }

    public async Task<Flight?> FindAsync(string flightNumber)
    {
        return await flights.FindAsync(flightNumber);
    }
}
