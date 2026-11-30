using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Linq;

namespace Battle_Simulator
{
    internal class Program
    {
       
        static void Main(string[] args)
        {
            List<Character> characters = CharacterRepository.LoadCharacters(); // Load characters from the JSON file or use default characters if the file is missing or empty.
            bool isRunning = true; // Variable to control the main loop of the program.

            while (isRunning)
            {
                Console.Clear(); // Clear the console for a fresh display.
                GameTitle.PrintTitle(); // Print the game title again for each iteration of the loop.
                Console.WriteLine("Characters Loaded: " + characters.Count);
                Console.WriteLine("1. Start Battle");
                Console.WriteLine("2. Search for a character");
                Console.WriteLine("3. Sort Characters");
                Console.WriteLine("4. View Characters");
                Console.WriteLine("5. Exit");
                Console.Write("\n Please enter a number to choose an option: ");

                string input = Console.ReadLine(); // Read user input from the console.

                switch (input)
                {
                    case "1":
                        BattleEngine.StartBattle(characters); // Start the battle sequence with the loaded characters.`
                        CharacterRepository.SaveCharacters(characters); // Save the characters after the battle to persist any changes.
                        break;
                    case "2":
                        // Search for a character logic here
                        CharacterService.SearchCharacters(characters);
                        break;
                    case "3":
                        // Sort Characters logic here
                        CharacterService.SortCharacters(characters);
                        break;
                    case "4":
                        // View Characters logic here
                        CharacterService.ViewAllCharacters(characters);
                        break;
                    case "5":
                        isRunning = false; // Set isRunning to false to exit the loop and end the program.
                        Console.WriteLine("Exiting the game. Goodbye!");
                        break;
                    default: // Handle invalid input
                        Console.WriteLine("Invalid input. Please enter a number between 1 and 5.");
                        break;
                }
                if (isRunning) // Only prompt to continue if the program is still running.
                {
                    Console.WriteLine("\n Press Enter to continue...");
                    Console.ReadLine(); // Wait for user input before continuing the loop.
                }
            }
        }
    }
}
