using AirportTicketBooking.Models;
using AirportTicketBooking.Search;
using AirportTicketBooking.Services;

namespace AirportTicketBooking.UI;

public sealed class PassengerMenu(PassengerService passengers, FlightService flights, BookingService bookings)
{
    public async Task RunAsync()
    {
        var passenger = await SignInAsync();
        if (passenger == null)
        {
            return;
        }

        ConsoleOutput.Success($"Welcome, {passenger.FullName}!");

        while (true)
        {
            ConsoleOutput.Title($"Passenger: {passenger.FullName}");
            Console.WriteLine("  1) Search available flights");
            Console.WriteLine("  2) Book a flight");
            Console.WriteLine("  3) View my bookings");
            Console.WriteLine("  4) Modify a booking");
            Console.WriteLine("  5) Cancel a booking");
            Console.WriteLine("  0) Sign out");

            var choice = ConsoleInput.ReadNumber("Choose an option", 0, 5);
            if (choice == 0)
            {
                return;
            }

            // if something is not allowed the service throws AppException, we print it and show the menu again
            try
            {
                switch (choice)
                {
                    case 1: await SearchAsync(); break;
                    case 2: await BookAsync(passenger); break;
                    case 3: await ShowBookingsAsync(passenger); break;
                    case 4: await ModifyAsync(passenger); break;
                    case 5: await CancelAsync(passenger); break;
                }
            }
            catch (AppException exception)
            {
                ConsoleOutput.Error(exception.Message);
            }
        }
    }

    private async Task<Passenger?> SignInAsync()
    {
        ConsoleOutput.Title("Passenger sign in");
        var passport = ConsoleInput.ReadRequired("Passport number");

        var existing = await passengers.FindAsync(passport);
        if (existing != null)
        {
            return existing;
        }

        ConsoleOutput.Info("No passenger has this passport number yet, so a new profile will be created.");
        var name = ConsoleInput.ReadRequired("Full name");

        try
        {
            return await passengers.RegisterAsync(passport, name);
        }
        catch (AppException exception)
        {
            ConsoleOutput.Error(exception.Message);
            return null;
        }
    }

    private async Task<List<Flight>> SearchAsync()
    {
        ConsoleOutput.Title("Search flights");
        ConsoleOutput.Info("Leave a question blank to skip it.");

        var criteria = new FlightSearchCriteria
        {
            DepartureCountry = ConsoleInput.ReadOptional("Departure country (blank = any)"),
            DestinationCountry = ConsoleInput.ReadOptional("Destination country (blank = any)"),
            DepartureAirport = ConsoleInput.ReadOptional("Departure airport (blank = any)"),
            ArrivalAirport = ConsoleInput.ReadOptional("Arrival airport (blank = any)"),
            DepartureDate = ConsoleInput.ReadOptionalDate("Departure date"),
            Class = ConsoleInput.ReadOptionalClass(),
            MaxPrice = ConsoleInput.ReadOptionalDecimal("Maximum price"),
        };

        var results = await flights.SearchAsync(criteria);
        Console.WriteLine();
        ConsoleOutput.PrintFlights(results);
        return results;
    }

    private async Task BookAsync(Passenger passenger)
    {
        var results = await SearchAsync();
        if (results.Count == 0)
        {
            return;
        }

        var flightNumber = ConsoleInput.ReadRequired("Flight number to book");
        var flight = await flights.FindAsync(flightNumber);
        if (flight == null)
        {
            ConsoleOutput.Error($"Flight '{flightNumber}' was not found.");
            return;
        }

        var flightClass = ChooseClass(flight);
        var booking = await bookings.BookAsync(passenger.Id, flight.FlightNumber, flightClass);

        ConsoleOutput.Success($"Booked! Your booking ID is {booking.Id}. Price: {ConsoleOutput.Price(booking.Price)}.");
    }

    private async Task<List<BookingDetails>> ShowBookingsAsync(Passenger passenger)
    {
        var myBookings = await bookings.GetForPassengerAsync(passenger.Id);
        ConsoleOutput.PrintBookings(myBookings, showPassenger: false);
        return myBookings;
    }

    private async Task ModifyAsync(Passenger passenger)
    {
        var myBookings = await ShowBookingsAsync(passenger);
        if (myBookings.Count == 0)
        {
            return;
        }

        var bookingId = ConsoleInput.ReadRequired("Booking ID to modify");

        var newFlightNumber = ConsoleInput.ReadRequired("New flight number (type the same one to only change the class)");
        var newFlight = await flights.FindAsync(newFlightNumber);
        if (newFlight == null)
        {
            ConsoleOutput.Error($"Flight '{newFlightNumber}' was not found.");
            return;
        }

        var newClass = ChooseClass(newFlight);
        var updated = await bookings.ModifyAsync(passenger.Id, bookingId, newFlight.FlightNumber, newClass);

        ConsoleOutput.Success($"Booking {updated.Id} updated. New price: {ConsoleOutput.Price(updated.Price)}.");
    }

    private async Task CancelAsync(Passenger passenger)
    {
        var myBookings = await ShowBookingsAsync(passenger);
        if (myBookings.Count == 0)
        {
            return;
        }

        var bookingId = ConsoleInput.ReadRequired("Booking ID to cancel");
        if (!ConsoleInput.Confirm($"Are you sure you want to cancel booking {bookingId}?"))
        {
            return;
        }

        await bookings.CancelAsync(passenger.Id, bookingId);
        ConsoleOutput.Success($"Booking {bookingId} was cancelled.");
    }

    // shows only the classes this flight has, with their prices
    private static FlightClass ChooseClass(Flight flight)
    {
        var offered = flight.OfferedClasses.ToList();

        for (var i = 0; i < offered.Count; i++)
        {
            Console.WriteLine($"  {i + 1}) {offered[i].ToDisplayName()} - {ConsoleOutput.Price(flight.GetPrice(offered[i]))}");
        }

        var number = ConsoleInput.ReadNumber("Class", 1, offered.Count);
        return offered[number - 1]; // -1 because the list starts from 0
    }
}
