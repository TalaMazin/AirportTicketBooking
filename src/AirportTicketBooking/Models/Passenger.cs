namespace AirportTicketBooking.Models;
public sealed record Passenger(string Id, string FullName);
// recocrd is used to create a class with value-based equality and immutability.
// used to represent data unlike a class which is used to represent behavior.
// var passenger = new Passenger("1", "Mohammad"); // creates a new instance of Passenger
// var updatedPassenger = passenger with { FullName = "Ahmad" }; // creates a new instance with updated FullName