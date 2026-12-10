using System.Reflection;
using AirportTicketBooking.Models;

namespace AirportTicketBooking.Validation;

// checks a flight using the attributes in Flight.cs (with reflection)
public static class FlightValidator
{
    // returns a list of error messages (empty list = the flight is valid)
    public static List<string> Validate(Flight flight)
    {
        var errors = new List<string>();

        foreach (var property in GetFields())
        {
            string fieldName = ToDisplayName(property.Name);   // e.g. "Departure Date"
            object? value = property.GetValue(flight);         // e.g. 2027-03-15 08:30
            var rules = property.GetCustomAttributes<ValidationRuleAttribute>().ToList();   // e.g. [Required], [FutureDate]

            // empty value: the only thing to check is if it's required
            if (IsMissing(value))
            {
                if (rules.Any(r => r is RequiredAttribute))
                {
                    errors.Add(fieldName + " is required.");
                }
                continue;
            }

            // not empty: check every rule
            foreach (var rule in rules)
            {
                if (!rule.IsValid(value!))
                {
                    errors.Add($"{fieldName} is not valid: {rule.Description}.");
                }
            }
        }

        // these rules compare two fields so I wrote them as normal ifs
        if (flight.DepartureAirport != "" && flight.DepartureAirport.ToLower() == flight.ArrivalAirport.ToLower())
        {
            errors.Add("Arrival Airport must be different from Departure Airport.");
        }

        // if BusinessPrice is null this is false, so no error (null means no business class)
        if (flight.BusinessPrice < flight.EconomyPrice)
        {
            errors.Add("Business Price must not be less than Economy Price.");
        }

        if (flight.FirstClassPrice < flight.EconomyPrice || flight.FirstClassPrice < flight.BusinessPrice)
        {
            errors.Add("First Class Price must not be less than the Economy and Business prices.");
        }

        return errors;
    }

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
            result.Add($"{name}:\n  Type: {type}\n  Constraint: {string.Join(", ", constraints)}");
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
