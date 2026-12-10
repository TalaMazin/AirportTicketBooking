namespace AirportTicketBooking.Storage;
public abstract class CsvRepository<T>(string filePath) where T : class
{
    public abstract string Header { get; }

    protected abstract string GetId(T item);

    protected abstract string ToLine(T item);

    protected abstract T FromValues(string[] values);

    public async Task<List<T>> GetAllAsync()
    {
        List<T> items = [];

        if (!File.Exists(filePath))
        {
            return items; // nothing has been saved yet
        }

        var lines = await File.ReadAllLinesAsync(filePath);
        var columnCount = Header.Split(',').Length;

        // lines[0] is the header, so the data starts at lines[1].
        for (var i = 1; i < lines.Length; i++)
        {
            if (lines[i] == "")
            {
                continue; // skip empty lines
            }

            var values = lines[i].Split(',');

            try
            {
                if (values.Length != columnCount)
                {
                    throw new FormatException($"expected {columnCount} values but found {values.Length}");
                }

                items.Add(FromValues(values));
            }
            catch (FormatException exception)
            {
                throw new InvalidDataException($"{filePath}, line {i + 1} is not valid: {exception.Message}");
            }
        }

        return items;
    }
    public async Task<T?> FindAsync(string id)
    {
        var items = await GetAllAsync();
        return items.FirstOrDefault(item => GetId(item).Equals(
                                        id.Trim(), 
                                        StringComparison.OrdinalIgnoreCase));
    }

    public async Task AddAsync(T item)
    {
        await AddManyAsync([item]);
    }

    public async Task AddManyAsync(List<T> newItems)
    {
        var items = await GetAllAsync();
        items.AddRange(newItems);
        await SaveAsync(items);
    }

    public async Task UpdateAsync(T item)
    {
        var items = await GetAllAsync();
        var index = items.FindIndex(existing => GetId(existing) == GetId(item));
        items[index] = item;
        await SaveAsync(items);
    }

    public async Task DeleteAsync(string id)
    {
        var items = await GetAllAsync();
        items.RemoveAll(item => GetId(item) == id);
        await SaveAsync(items);
    }

    private async Task SaveAsync(List<T> items)
    {
        // The first time we save, the data folder may not exist yet.
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(filePath))!);

        List<string> lines = [Header];
        foreach (var item in items)
        {
            lines.Add(ToLine(item));
        }

        await File.WriteAllLinesAsync(filePath, lines);
    }
}
