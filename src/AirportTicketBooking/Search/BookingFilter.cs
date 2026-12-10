using AirportTicketBooking.Models;

namespace AirportTicketBooking.Search;

public sealed record BookingFilter
{
    public string? FlightNumber { get; init; }
    public decimal? MinPrice { get; init; }
    public decimal? MaxPrice { get; init; }
    public string? DepartureCountry { get; init; }
    public string? DestinationCountry { get; init; }
    public DateOnly? DepartureDate { get; init; }
    public string? DepartureAirport { get; init; }
    public string? ArrivalAirport { get; init; }

    public string? Passenger { get; init; }

    public FlightClass? Class { get; init; }
}
