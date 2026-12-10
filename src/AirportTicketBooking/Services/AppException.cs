namespace AirportTicketBooking.Services;


public sealed class AppException(string message) : Exception(message);
