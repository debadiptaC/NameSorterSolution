using NameSorter.Models;

namespace NameSorter.Services;

public interface INameSorterService
{
    IEnumerable<PersonName> Sort(IEnumerable<string> rawNames);
}

public sealed class NameSorterService : INameSorterService
{
    public IEnumerable<PersonName> Sort(IEnumerable<string> rawNames)
    {
        ArgumentNullException.ThrowIfNull(rawNames);

        return rawNames
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Select(PersonName.Parse)
            .OrderBy(person => person)
            .ToList();
    }
}