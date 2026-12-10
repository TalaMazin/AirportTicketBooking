using AirportTicketBooking.Models;
using AirportTicketBooking.Search;
using AirportTicketBooking.Storage;

namespace AirportTicketBooking.Services;

public sealed class BookingService(BookingRepository bookings, FlightRepository flights, PassengerRepository passengers)
{
    public async Task<Booking> BookAsync(string passengerId, string flightNumber, FlightClass flightClass)
    {
        var flight = await GetFlightAsync(flightNumber);
        CheckFlight(flight, flightClass);

        if (await HasBookingOnFlightAsync(passengerId, flight.FlightNumber))
        {
            throw new AppException($"You already have a booking on flight {flight.FlightNumber}.");
        }

        var booking = new Booking
        {
            Id = await CreateBookingIdAsync(),
            FlightNumber = flight.FlightNumber,
            PassengerId = passengerId,
            Class = flightClass,
            Price = flight.GetPrice(flightClass)!.Value, // ! is safe: CheckFlight made sure the class is offered
            BookedAt = DateTime.Now,
        };

        await bookings.AddAsync(booking);
        return booking;
    }

    public async Task<Booking> ModifyAsync(string passengerId, string bookingId, string newFlightNumber, FlightClass newClass)
    {
        var booking = await GetChangeableBookingAsync(passengerId, bookingId);
        var newFlight = await GetFlightAsync(newFlightNumber);
        CheckFlight(newFlight, newClass);

        // moving to a different flight: the passenger can't already have a booking on it
        // (staying on the same flight to change the class is fine)
        bool movingToOtherFlight = newFlight.FlightNumber != booking.FlightNumber;
        if (movingToOtherFlight && await HasBookingOnFlightAsync(passengerId, newFlight.FlightNumber))
        {
            throw new AppException($"You already have a booking on flight {newFlight.FlightNumber}.");
        }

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

        var result = new List<BookingDetails>();

        foreach (var booking in allBookings)
        {
            // find the flight and the passenger of this booking
            var flight = allFlights.FirstOrDefault(f => f.FlightNumber == booking.FlightNumber);
            var passenger = allPassengers.FirstOrDefault(p => p.Id == booking.PassengerId);

            if (flight != null && passenger != null)
            {
                result.Add(new BookingDetails(booking, flight, passenger));
            }
        }

        return result;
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

    // the flight must not have left yet, and it must have this class
    private static void CheckFlight(Flight flight, FlightClass flightClass)
    {
        if (flight.HasDeparted(DateTime.Now))
        {
            throw new AppException($"Flight {flight.FlightNumber} has already departed.");
        }

        if (!flight.Offers(flightClass))
        {
            throw new AppException($"Flight {flight.FlightNumber} does not offer {flightClass.ToDisplayName()} class.");
        }

    }

    // a passenger can't book the same flight twice
    private async Task<bool> HasBookingOnFlightAsync(string passengerId, string flightNumber)
    {
        var allBookings = await bookings.GetAllAsync();
        return allBookings.Any(b => b.PassengerId == passengerId && b.FlightNumber == flightNumber);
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
    // the next id is the biggest number + 1, for example: BK-1, BK-2 -> BK-3
    private async Task<string> CreateBookingIdAsync()
    {
        var allBookings = await bookings.GetAllAsync();
        int biggest = 0;

        foreach (var booking in allBookings)
        {
            if (int.TryParse(booking.Id.Replace("BK-", ""), out int number) && number > biggest)
            {
                biggest = number;
            }
        }

        return "BK-" + (biggest + 1);
    }
}
