using NameSorter.Models;
using NameSorter.Services;

namespace NameSorter.Tests;

public class NameSorterServiceTests
{
    private readonly NameSorterService _sut = new();

    [Fact]
    public void Sort_OrdersByLastNameThenGivenNamesCorrectly()
    {
        // Arrange
        var unsorted = new[]
        {
            "Janet Parsons",
            "Vaughn Lewis",
            "Adonis Julius Archer",
            "Shelby Nathan Yoder",
            "Marin Alvarez",
            "London Lindsey",
            "Beau Tristan Bentley",
            "Leo Gardner",
            "Hunter Uriah Mathew Clarke",
            "Mikayla Lopez",
            "Frankie Conner Ritter"
        };

        var expected = new[]
        {
            "Marin Alvarez",
            "Adonis Julius Archer",
            "Beau Tristan Bentley",
            "Hunter Uriah Mathew Clarke",
            "Leo Gardner",
            "Vaughn Lewis",
            "London Lindsey",
            "Mikayla Lopez",
            "Janet Parsons",
            "Frankie Conner Ritter",
            "Shelby Nathan Yoder"
        };

        var result = _sut.Sort(unsorted).Select(x => x.FullName).ToArray();
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Sort_SameLastName_OrdersBySequentialGivenNames()
    {
        var unsorted = new[]
        {
            "John Adam Zach Smith",
            "John Adam Smith",
            "John Aaron Smith",
            "Jane Smith"
        };

        var expected = new[]
        {
            "Jane Smith",
            "John Aaron Smith",
            "John Adam Smith",
            "John Adam Zach Smith"
        };
        var result = _sut.Sort(unsorted).Select(x => x.FullName).ToArray();

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("Madonna")] 
    [InlineData("One Two Three Four Five")] 
    public void Parse_InvalidNameCount_ThrowsFormatException(string invalidName)
    {
        Assert.Throws<FormatException>(() => PersonName.Parse(invalidName));
    }
}