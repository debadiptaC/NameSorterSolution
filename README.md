# Name Sorter

A lightweight .NET console application that reads a list of full names from a text file, sorts them alphabetically by last name and then by given names, prints the result to the console, and saves the output to a new file.

## Rules & Constraints

* Each name must contain **1 last name** and **1 to 3 given names** (2 to 4 words total).
* Sorting is case-insensitive and prioritizes the **last name** first, followed by **given names** in order.

## Prerequisites

* [.NET SDK](https://microsoft.com) (v8.0 or later recommended)

## Getting Started

1. **Clone or navigate to the project directory:**
   ```bash
   cd Name_Sorter
   ```

2. **Prepare the input file:**
   Ensure a file named `unsorted-names-list.txt` exists in the root directory of the project, containing one full name per line.

   **Example `unsorted-names-list.txt`:**
   ```text
   Janet Parsons
   Vaughn Lewis
   Adonis Julius Archer
   Shelby Nathan Yoder
   Marin Alvarez
   London Lindsey
   Mikayla Lopez
   Frankie Conner Ritter
   ```

3. **Run the application:**
   ```bash
   dotnet run
   ```

## Output

Running the application will:
1. Print the sorted list of names directly to the terminal.
2. Generate (or overwrite) `sorted-names-list.txt` in the root directory with the sorted results.

**Example Output:**
```text
Marin Alvarez
Adonis Julius Archer
Beau Tristan Bentley
Hunter Uriah Mathew Clarke
Leo Gardner
Vaughn Lewis
London Lindsey
Mikayla Lopez
Janet Parsons
Frankie Conner Ritter
Shelby Nathan Yoder
```

## Project Structure
```text
Name_Sorter/
├── Program.cs                 # Main entry point, file I/O, and PersonName sorting logic
├── Name_Sorter.csproj          # .NET project configuration
├── unsorted-names-list.txt    # Input file (user-provided)
├── sorted-names-list.txt      # Generated output file
└── README.md                  # Project documentation
```
