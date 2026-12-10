using AirportTicketBooking.Models;

namespace AirportTicketBooking.Search;

// extension methods for searching flights and filtering bookings
// if a search field is null (the user left it empty) we just skip it
public static class QueryExtensions
{
    public static IEnumerable<Flight> Matching(this IEnumerable<Flight> flights, FlightSearchCriteria criteria)
    {
        var result = flights;

        if (criteria.Class != null)
        {
            result = result.Where(f => f.Offers(criteria.Class.Value));
        }

        if (criteria.MaxPrice != null)
        {
            if (criteria.Class != null)
            {
                result = result.Where(f => f.GetPrice(criteria.Class.Value) <= criteria.MaxPrice);
            }
            else
            {
                // no class chosen, so the flight is ok if any of its classes is cheap enough
                result = result.Where(f => f.OfferedClasses.Any(c => f.GetPrice(c) <= criteria.MaxPrice));
            }
        }

        if (criteria.DepartureCountry != null)
        {
            result = result.Where(f => f.DepartureCountry.ToLower().Contains(criteria.DepartureCountry.ToLower()));
        }

        if (criteria.DestinationCountry != null)
        {
            result = result.Where(f => f.DestinationCountry.ToLower().Contains(criteria.DestinationCountry.ToLower()));
        }

        if (criteria.DepartureAirport != null)
        {
            result = result.Where(f => f.DepartureAirport.ToLower().Contains(criteria.DepartureAirport.ToLower()));
        }

        if (criteria.ArrivalAirport != null)
        {
            result = result.Where(f => f.ArrivalAirport.ToLower().Contains(criteria.ArrivalAirport.ToLower()));
        }

        if (criteria.DepartureDate != null)
        {
            result = result.Where(f => DateOnly.FromDateTime(f.DepartureDate) == criteria.DepartureDate);
        }

        return result.OrderBy(f => f.DepartureDate);
    }

    public static IEnumerable<BookingDetails> Matching(this IEnumerable<BookingDetails> bookings, BookingFilter filter)
    {
        var result = bookings;

        if (filter.FlightNumber != null)
        {
            result = result.Where(b => b.Flight.FlightNumber.ToLower() == filter.FlightNumber.ToLower());
        }

        if (filter.MinPrice != null)
        {
            result = result.Where(b => b.Booking.Price >= filter.MinPrice);
        }

        if (filter.MaxPrice != null)
        {
            result = result.Where(b => b.Booking.Price <= filter.MaxPrice);
        }

        if (filter.Class != null)
        {
            result = result.Where(b => b.Booking.Class == filter.Class);
        }

        if (filter.DepartureCountry != null)
        {
            result = result.Where(b => b.Flight.DepartureCountry.ToLower().Contains(filter.DepartureCountry.ToLower()));
        }

        if (filter.DestinationCountry != null)
        {
            result = result.Where(b => b.Flight.DestinationCountry.ToLower().Contains(filter.DestinationCountry.ToLower()));
        }

        if (filter.DepartureAirport != null)
        {
            result = result.Where(b => b.Flight.DepartureAirport.ToLower().Contains(filter.DepartureAirport.ToLower()));
        }

        if (filter.ArrivalAirport != null)
        {
            result = result.Where(b => b.Flight.ArrivalAirport.ToLower().Contains(filter.ArrivalAirport.ToLower()));
        }

        if (filter.DepartureDate != null)
        {
            result = result.Where(b => DateOnly.FromDateTime(b.Flight.DepartureDate) == filter.DepartureDate);
        }

        if (filter.Passenger != null)
        {
            // the manager can type the passport number or part of the name
            var text = filter.Passenger.ToLower();
            result = result.Where(b => b.Passenger.Id.ToLower() == text || b.Passenger.FullName.ToLower().Contains(text));
        }

        return result.OrderBy(b => b.Flight.DepartureDate);
    }
}
