using Battle_Simulator;
using System;
using System.Collections.Generic;

/// <summary>
/// Provides character displayy, manual linear search, and manual bubble sort operations.
/// </summary>
public static class CharacterService
{
    public static void ViewAllCharacters(List<Character> characters)
    {
        // Guard against an empty or null roster before iterating
        Console.WriteLine("\n--- All Characters ---");
        if (characters == null || characters.Count == 0)
        {
            Console.WriteLine("No characters available.");
            return;
        }

        foreach (Character c in characters)
        {
            Console.WriteLine($"ID: {c.Id} | Name: {c.Name} | Type: {c.Type} | HP: {c.Health}/{c.MaxHealth} | ATK: {c.AttackPower} | DEF: {c.Defence}");
        }
    }

    public static void SearchCharacters(List<Character> characters)
    {
        if (characters == null || characters.Count == 0)
        {
            Console.WriteLine("No characters available to search.");
            return;
        }

        Console.WriteLine("\n=== Search Characters ===");
        Console.WriteLine("Available characters:");
        foreach (Character c in characters)
        {
            Console.WriteLine($"ID: {c.Id} | Name: {c.Name} | Type: {c.Type}");
        }
        
        Console.WriteLine("\nEnter the name or ID of the character you want to search for:");
        string query = Console.ReadLine();

        // Prevent empty search queries from running
        if (string.IsNullOrEmpty(query))
        {
            Console.WriteLine("Search input cannot be empty.");
            return;
        }

        List<Character> matches = ManualLinearSearch(characters, query); 

        if (matches.Count == 0)
        {
            Console.WriteLine($"No characters found matching '{query}'.");
        }
        else
        {
            Console.WriteLine($"\n--- Search Results ({matches.Count}) ---");
            foreach (Character c in matches)
            {
                Console.WriteLine($"ID: {c.Id} | Name: {c.Name} | Type: {c.Type} | HP: {c.Health}/{c.MaxHealth} | ATK: {c.AttackPower} | DEF: {c.Defence}");
            }
        }
    }
    /// <summary>
    /// Manual linear search iterating through the roster to match Name or ID
    /// without relying on built-in LINQ search methods.
    /// </summary>
    public static List<Character> ManualLinearSearch(List<Character> characters, string query)
    {
        List<Character> results = new List<Character>();
        // check if the query is a valid integer so we can match by ID or name
        bool isIdSearch = int.TryParse(query, out int searchId);

        foreach (Character c in characters)
        {
            if ((isIdSearch && c.Id == searchId) ||
                c.Name.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                results.Add(c);
            }
        }

        return results;
    }

    public static void SortCharacters(List<Character> characters)
    {
        if (characters == null || characters.Count == 0)
        {
            Console.WriteLine("No characters to sort.");
            return;
        }

        Console.WriteLine("\nSort characters by:");
        Console.WriteLine("1. Health (Highest to Lowest)");
        Console.WriteLine("2. Name (A to Z)");
        Console.Write("Choose an option (1 or 2): ");
        string choice = Console.ReadLine();

        List<Character> sorted;
        if (choice == "1")
        {
            sorted = ManualBubbleSortByHealth(characters);
            Console.WriteLine("\n--- Characters Sorted by Health (Descending) ---");
        }
        else if (choice == "2")
        {
            sorted = ManualBubbleSortByName(characters);
            Console.WriteLine("\n--- Characters Sorted by Name (A-Z) ---");
        }
        else
        {
            Console.WriteLine("Invalid sort option.");
            return;
        }

        foreach (Character c in sorted)
        {
            Console.WriteLine($"ID: {c.Id} | Name: {c.Name} | Type: {c.Type} | HP: {c.Health}/{c.MaxHealth} | ATK: {c.AttackPower} | DEF: {c.Defence}");
        }
    }

    /// <summary>
    /// Manual bubble sort ordering characters by Health (highest to lowest)
    /// by comparing and swapping adjacent elements.
    /// </summary>
    public static List<Character> ManualBubbleSortByHealth(List<Character> characters)
    {
        List<Character> list = new List<Character>(characters);
        int n = list.Count;

        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - i - 1; j++)
            {
                // swap adjacent characters if the current one has lower health (decending order)
                if (list[j].Health < list[j + 1].Health)
                {
                    Character temp = list[j];
                    list[j] = list[j + 1];
                    list[j + 1] = temp;
                }
            }
        }

        return list;
    }

    /// <summary>
    /// Manual bubble sort ordering characters alphabetically by Name (A-Z)
    /// using case-insensitive string comparison and adjacent swaps.
    /// </summary>
    public static List<Character> ManualBubbleSortByName(List<Character> characters)
    {
        List<Character> list = new List<Character>(characters);
        int n = list.Count;

        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - i - 1; j++)
            {
                //swap adjacent characters if out of alphabetical order (case-insensitive)
                if (string.Compare(list[j].Name, list[j + 1].Name, StringComparison.OrdinalIgnoreCase) > 0)
                {
                    Character temp = list[j];
                    list[j] = list[j + 1];
                    list[j + 1] = temp;
                }
            }
        }

        return list;
    }
}