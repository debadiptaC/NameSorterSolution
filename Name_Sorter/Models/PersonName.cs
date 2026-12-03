namespace NameSorter.Models;

public sealed record PersonName : IComparable<PersonName>
{
    public string LastName { get; }
    public IReadOnlyList<string> GivenNames { get; }
    public string FullName { get; }

    private PersonName(string lastName, IReadOnlyList<string> givenNames, string fullName)
    {
        LastName = lastName;
        GivenNames = givenNames;
        FullName = fullName;
    }
    public static PersonName Parse(string rawName)
    {
        if (string.IsNullOrWhiteSpace(rawName))
            throw new ArgumentException("Name cannot be null or whitespace.", nameof(rawName));

        var parts = rawName.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        // Must have at least 1 given name + 1 last name (min 2)
        // Must have at most 3 given names + 1 last name (max 4)
        if (parts.Length < 2 || parts.Length > 4)
        {
            throw new FormatException(
                $"Invalid name format: '{rawName}'. A name must contain 1 to 3 given names and 1 last name.");
        }

        var lastName = parts[^1];
        var givenNames = parts[..^1];
        var normalizedFullName = string.Join(" ", parts);

        return new PersonName(lastName, givenNames, normalizedFullName);
    }
    public int CompareTo(PersonName? other)
    {
        if (other is null) return 1;

        int lastNameComparison = string.Compare(LastName, other.LastName, StringComparison.OrdinalIgnoreCase);
        if (lastNameComparison != 0)
            return lastNameComparison;

        int minGivenNames = Math.Min(GivenNames.Count, other.GivenNames.Count);
        for (int i = 0; i < minGivenNames; i++)
        {
            int givenNameComparison = string.Compare(GivenNames[i], other.GivenNames[i], StringComparison.OrdinalIgnoreCase);
            if (givenNameComparison != 0)
                return givenNameComparison;
        }

        return GivenNames.Count.CompareTo(other.GivenNames.Count);
    }
    public override string ToString() => FullName;
}