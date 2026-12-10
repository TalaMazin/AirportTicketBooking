using System.Reflection;
using AirportTicketBooking.Models;
using AirportTicketBooking.Storage;

namespace AirportTicketBooking.Validation;

public sealed record ValidationError(string Field, string Message);

// checks a flight using the attributes in Flight.cs (with reflection)
// so if I add a new attribute there, it gets checked here and shown to the manager automatically
public static class FlightValidator
{
    public static List<ValidationError> Validate(Flight flight)
    {
        var errors = new List<ValidationError>();

        foreach (var property in GetFields())
        {
            string fieldName = ToDisplayName(property.Name);
            object? value = property.GetValue(flight);
            var rules = property.GetCustomAttributes<ValidationRuleAttribute>().ToList();

            // if the value is empty, we only check if it was required
            if (IsMissing(value))
            {
                if (rules.Any(r => r is RequiredAttribute))
                {
                    errors.Add(new ValidationError(fieldName, fieldName + " is required."));
                }
                continue;
            }

            foreach (var rule in rules)
            {
                if (!rule.IsValid(value!))
                {
                    string text = value is DateTime date ? CsvFormat.FormatDate(date) : value!.ToString()!;
                    errors.Add(new ValidationError(fieldName, $"{fieldName} '{text}' is not valid: {rule.Description}."));
                }
            }
        }

        // these rules compare two fields so I wrote them as normal ifs
        if (flight.DepartureAirport != "" && flight.DepartureAirport.ToLower() == flight.ArrivalAirport.ToLower())
        {
            errors.Add(new ValidationError("Arrival Airport", "Arrival Airport must be different from Departure Airport."));
        }

        // if BusinessPrice is null this is false, so no error (null means no business class)
        if (flight.BusinessPrice < flight.EconomyPrice)
        {
            errors.Add(new ValidationError("Business Price", "Business Price must not be less than Economy Price."));
        }

        if (flight.FirstClassPrice < flight.EconomyPrice || flight.FirstClassPrice < flight.BusinessPrice)
        {
            errors.Add(new ValidationError("First Class Price", "First Class Price must not be less than the Economy and Business prices."));
        }

        return errors;
    }

    // for the "show validation rules" option in the manager menu
    // one line per field, e.g. "Departure Date: Type: Date Time, Constraint: Required, Allowed Range (today → future)"
    public static List<string> DescribeRules()
    {
        var result = new List<string>();

        foreach (var property in GetFields())
        {
            var constraints = new List<string>();
            var rules = property.GetCustomAttributes<ValidationRuleAttribute>().ToList();

            if (!rules.Any(r => r is RequiredAttribute))
            {
                constraints.Add("Optional");
            }

            foreach (var rule in rules)
            {
                constraints.Add(rule.Description);
            }

            string name = ToDisplayName(property.Name);
            string type = GetTypeName(property.PropertyType);
            result.Add($"{name}: Type: {type}, Constraint: {string.Join(", ", constraints)}");
        }

        return result;
    }

    // only properties with a setter (OfferedClasses has no setter so it's skipped)
    private static List<PropertyInfo> GetFields()
    {
        return typeof(Flight).GetProperties().Where(p => p.CanWrite).ToList();
    }

    private static bool IsMissing(object? value)
    {
        if (value == null)
            return true;

        if (value is string text)
            return text.Trim() == "";

        if (value is DateTime date)
            return date == default; // default date = 0001-01-01

        if (value is decimal number)
            return number == 0;

        return false;
    }

    private static string GetTypeName(Type type)
    {
        if (type == typeof(string))
            return "Free Text";

        if (type == typeof(DateTime))
            return "Date Time";

        if (type == typeof(decimal) || type == typeof(decimal?))
            return "Decimal Number";

        return type.Name;
    }

    // "DepartureDate" -> "Departure Date"
    private static string ToDisplayName(string name)
    {
        string result = "";

        foreach (char c in name)
        {
            if (char.IsUpper(c) && result != "")
            {
                result += " ";
            }
            result += c;
        }

        return result;
    }
}
