using Battle_Simulator;
using System;
using System.Collections.Generic;

public static class CharacterService
{
    public static void ViewAllCharacters(List<Character> characters)
    {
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

    public static List<Character> ManualLinearSearch(List<Character> characters, string query)
    {
        List<Character> results = new List<Character>();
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

    public static List<Character> ManualBubbleSortByHealth(List<Character> characters)
    {
        List<Character> list = new List<Character>(characters);
        int n = list.Count;

        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - i - 1; j++)
            {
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

    public static List<Character> ManualBubbleSortByName(List<Character> characters)
    {
        List<Character> list = new List<Character>(characters);
        int n = list.Count;

        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - i - 1; j++)
            {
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