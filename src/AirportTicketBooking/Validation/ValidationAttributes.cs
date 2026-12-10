using System.Text.RegularExpressions;

namespace AirportTicketBooking.Validation;

// parent class for all my validation attributes
// each rule has a Description (shown to the manager) and IsValid (checks the value)
[AttributeUsage(AttributeTargets.Property)]
public abstract class ValidationRuleAttribute : Attribute
{
    public abstract string Description { get; }

    public abstract bool IsValid(object value);
}

public sealed class RequiredAttribute : ValidationRuleAttribute
{
    public override string Description => "Required";

    // empty values are checked in FlightValidator, so if we get here the value is filled
    public override bool IsValid(object value)
    {
        return true;
    }
}

public sealed class LengthAttribute(int min, int max) : ValidationRuleAttribute
{
    public override string Description => $"Length ({min} → {max} characters)";

    public override bool IsValid(object value)
    {
        int length = value.ToString()!.Length;
        return length >= min && length <= max;
    }
}

public sealed class RangeAttribute(double min, double max) : ValidationRuleAttribute
{
    public override string Description => $"Allowed Range ({min} → {max})";

    public override bool IsValid(object value)
    {
        double number = Convert.ToDouble(value);
        return number >= min && number <= max;
    }
}

// checks the text with a regex
public sealed class PatternAttribute(string pattern, string explanation) : ValidationRuleAttribute
{
    public override string Description => $"Format ({explanation})";

    public override bool IsValid(object value)
    {
        return Regex.IsMatch(value.ToString()!, pattern);
    }
}

// the date can't be in the past
public sealed class FutureDateAttribute : ValidationRuleAttribute
{
    public override string Description => "Allowed Range (today → future)";

    public override bool IsValid(object value)
    {
        return (DateTime)value >= DateTime.Today;
    }
}
