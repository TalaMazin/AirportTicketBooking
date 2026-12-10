namespace AirportTicketBooking.Storage;

public static class CsvFormat
{
    public const string DateFormat = "yyyy-MM-dd HH:mm";

// we convert the date/price form object to a string in a standard format
    public static string FormatDate(DateTime date) => date.ToString(DateFormat);
    public static string FormatPrice(decimal? price)
    {
        if (price == null)
        {
            return "";
        }

        return price.Value.ToString();
    }

    //we convert the string from the CSV file to a date/price in a standard format
    public static DateTime ParseDate(string text)
    {
        if (!DateTime.TryParse(text, out var date))
        {
            throw new FormatException($"'{text}' is not a date");
        }

        return date;
    }

    public static decimal ParsePrice(string text)
    {
        if (!decimal.TryParse(text, out var price))
        {
            throw new FormatException($"'{text}' is not a price");
        }

        return price;
    }

    public static decimal? ParseOptionalPrice(string text)
    {
        if (text == "")
        {
            return null;
        }

        return ParsePrice(text);
    }
}
