using AirportTicketBooking.Models;
using AirportTicketBooking.Search;
using AirportTicketBooking.Storage;

namespace AirportTicketBooking.Services;

public sealed class BookingService(BookingRepository bookings, FlightRepository flights, PassengerRepository passengers)
{
    public async Task<Booking> BookAsync(string passengerId, string flightNumber, FlightClass flightClass)
    {
        var flight = await GetFlightAsync(flightNumber);
        await CheckCanBookAsync(passengerId, flight, flightClass, bookingIdToIgnore: "");

        var booking = new Booking
        {
            Id = CreateBookingId(),
            FlightNumber = flight.FlightNumber,
            PassengerId = passengerId,
            Class = flightClass,
            Price = flight.GetPrice(flightClass)!.Value, // ! is safe: CheckCanBookAsync made sure the class is offered
            BookedAt = DateTime.Now,
        };

        await bookings.AddAsync(booking);
        return booking;
    }

    public async Task<Booking> ModifyAsync(string passengerId, string bookingId, string newFlightNumber, FlightClass newClass)
    {
        var booking = await GetChangeableBookingAsync(passengerId, bookingId);
        var newFlight = await GetFlightAsync(newFlightNumber);
        await CheckCanBookAsync(passengerId, newFlight, newClass, bookingIdToIgnore: booking.Id);

        // Booking is a record, so "with" makes a copy with only these properties changed.
        var updatedBooking = booking with
        {
            FlightNumber = newFlight.FlightNumber,
            Class = newClass,
            Price = newFlight.GetPrice(newClass)!.Value,
        };

        await bookings.UpdateAsync(updatedBooking);
        return updatedBooking;
    }

    public async Task CancelAsync(string passengerId, string bookingId)
    {
        var booking = await GetChangeableBookingAsync(passengerId, bookingId);
        await bookings.DeleteAsync(booking.Id);
    }

    public async Task<List<BookingDetails>> GetForPassengerAsync(string passengerId)
    {
        var allBookings = await GetAllDetailsAsync();

        return allBookings
            .Where(item => item.Passenger.Id == passengerId)
            .OrderBy(item => item.Flight.DepartureDate)
            .ToList();
    }

    public async Task<List<BookingDetails>> FilterAsync(BookingFilter filter)
    {
        var allBookings = await GetAllDetailsAsync();
        return allBookings.Matching(filter).ToList();
    }

    private async Task<List<BookingDetails>> GetAllDetailsAsync()
    {
        var allBookings = await bookings.GetAllAsync();
        var allFlights = await flights.GetAllAsync();
        var allPassengers = await passengers.GetAllAsync();

        var query =
            from booking in allBookings
            join flight in allFlights on booking.FlightNumber equals flight.FlightNumber
            join passenger in allPassengers on booking.PassengerId equals passenger.Id
            select new BookingDetails(booking, flight, passenger);

        return query.ToList();
    }

    private async Task<Flight> GetFlightAsync(string flightNumber)
    {
        var flight = await flights.FindAsync(flightNumber);
        if (flight == null)
        {
            throw new AppException($"Flight '{flightNumber}' was not found.");
        }

        return flight;
    }

    private async Task CheckCanBookAsync(string passengerId, Flight flight, FlightClass flightClass, string bookingIdToIgnore)
    {
        if (flight.HasDeparted(DateTime.Now))
        {
            throw new AppException($"Flight {flight.FlightNumber} has already departed.");
        }

        if (!flight.Offers(flightClass))
        {
            throw new AppException($"Flight {flight.FlightNumber} does not offer {flightClass.ToDisplayName()} class.");
        }

        // A passenger can't book the same flight twice.
        // When modifying, the booking being changed is ignored, so you can change class on the same flight.
        var allBookings = await bookings.GetAllAsync();
        var alreadyBooked = allBookings.Any(existing =>
            existing.Id != bookingIdToIgnore
            && existing.PassengerId == passengerId
            && existing.FlightNumber == flight.FlightNumber);

        if (alreadyBooked)
        {
            throw new AppException($"You already have a booking on flight {flight.FlightNumber}.");
        }
    }

    private async Task<Booking> GetChangeableBookingAsync(string passengerId, string bookingId)
    {
        var booking = await bookings.FindAsync(bookingId);
        if (booking == null || booking.PassengerId != passengerId)
        {
            throw new AppException($"You have no booking with ID '{bookingId}'.");
        }

        var flight = await GetFlightAsync(booking.FlightNumber);
        if (flight.HasDeparted(DateTime.Now))
        {
            throw new AppException($"Booking {booking.Id} can no longer be changed: flight {flight.FlightNumber} has departed.");
        }

        return booking;
    }
    private static string CreateBookingId() => "BK-" + Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();
}
