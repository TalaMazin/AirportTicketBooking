namespace AirportTicketBooking.Models;
// non-positional record 
public sealed record Booking
{
    public required string Id { get; init; }
    public required string FlightNumber { get; init; }
    public required string PassengerId { get; init; }
    public required FlightClass Class { get; init; }
    public required decimal Price { get; init; }
    public required DateTime BookedAt { get; init; }
}
