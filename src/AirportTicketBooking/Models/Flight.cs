using AirportTicketBooking.Validation;

namespace AirportTicketBooking.Models;
public sealed class Flight
{
    [Required]
    [Pattern(@"^[A-Z]{2}\d{1,4}$", "2 capital letters followed by 1-4 digits")]
    public string FlightNumber { get; init; } = string.Empty;

    [Required] // 	Declares that a value is mandatory.
    [Length(2, 60)] // declares that the string length must be between 2 and 60 characters.
    public string DepartureCountry { get; init; } = string.Empty;

    [Required]
    [Length(2, 60)]
    public string DestinationCountry { get; init; } = string.Empty;

    [Required]
    [FutureDate]
    public DateTime DepartureDate { get; init; }

    [Required]
    [Length(2, 100)]
    public string DepartureAirport { get; init; } = string.Empty;

    [Required]
    [Length(2, 100)]
    public string ArrivalAirport { get; init; } = string.Empty;

    [Required]
    [Range(1, 100_000)]
    public decimal EconomyPrice { get; init; }

    [Range(1, 100_000)] // no [Required]: null means the flight has no Business class
    public decimal? BusinessPrice { get; init; }

    [Range(1, 100_000)]
    public decimal? FirstClassPrice { get; init; }

    public decimal? GetPrice(FlightClass flightClass)
    {
        switch (flightClass)
        {
            case FlightClass.Economy:
                return EconomyPrice;
            case FlightClass.Business:
                return BusinessPrice;
            case FlightClass.FirstClass:
                return FirstClassPrice;
            default:
                return null;
        }
    }

    public bool Offers(FlightClass flightClass) => GetPrice(flightClass) is not null;

    public IEnumerable<FlightClass> OfferedClasses => Enum.GetValues<FlightClass>().Where(x => Offers(x));

    public bool HasDeparted(DateTime now) => DepartureDate <= now;
}
