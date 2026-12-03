using Microsoft.Extensions.DependencyInjection;
using NameSorter.Services;

// Configure Dependency Injection
var services = new ServiceCollection();
services.AddSingleton<INameSorterService, NameSorterService>();
using var serviceProvider = services.BuildServiceProvider();

// Validate CLI arguments
if (args.Length == 0 || string.IsNullOrWhiteSpace(args[0]))
{
    Console.Error.WriteLine("Usage: name-sorter <path-to-unsorted-names-file>");
    return 1;
}

string inputFilePath = args[0];
string outputFilePath = Path.Combine(Directory.GetCurrentDirectory(), "sorted-names-list.txt");

if (!File.Exists(inputFilePath))
{
    Console.Error.WriteLine($"Error: File not found at '{inputFilePath}'.");
    return 1;
}
try
{
    var sorterService = serviceProvider.GetRequiredService<INameSorterService>();

    // Read, sort, and output
    var unsortedLines = await File.ReadAllLinesAsync(inputFilePath);
    var sortedNames = sorterService.Sort(unsortedLines).Select(n => n.FullName).ToList();

    foreach (var name in sortedNames)
    {
        Console.WriteLine(name);
    }

    await File.WriteAllLinesAsync(outputFilePath, sortedNames);
    return 0;
}
catch (FormatException ex)
{
    Console.Error.WriteLine($"Validation Error: {ex.Message}");
    return 1;
}
catch (Exception ex)
{
    Console.Error.WriteLine($"An unexpected error occurred: {ex.Message}");
    return 1;
}