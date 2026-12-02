using battle_simulator;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading.Tasks;

namespace Battle_Simulator
{
    public static class CharacterRepository
    {
        public static string GetCharacterFilePath()
        {
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "characters.json");
        }
        /// <summary>
        /// Loads the character roster from characters.json using DataContractJsonSerializer,
        /// falling back to default characters if the file is missing or corrupted.
        /// </summary>
        public static List<Character> LoadCharacters()
        {
            string filePath = GetCharacterFilePath();

            try
            {
                if (!File.Exists(filePath))
                {
                    List<Character> defaults = CharacterFactory.GetDefaultCharacters();
                    SaveCharacters(defaults);
                    return defaults;
                }

                DataContractJsonSerializer serializer = new DataContractJsonSerializer(typeof(List<Character>));
                using (FileStream fs = new FileStream(filePath, FileMode.Open))
                {
                    List<Character> loaded = (List<Character>)serializer.ReadObject(fs);
                    return loaded ?? CharacterFactory.GetDefaultCharacters();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading characters: ({ex.Message}). Loading default roster");
                return CharacterFactory.GetDefaultCharacters();
            }
        }

        /// <summary>
        /// Serialises and saves the current character roster to characters.json
        /// with exception handling for file I/O errors.
        /// </summary>
        public static void SaveCharacters(List<Character> characters)
        {
            string filePath = GetCharacterFilePath();
            try
            {
                DataContractJsonSerializer serializer = new DataContractJsonSerializer(typeof(List<Character>));
                using (FileStream fs = new FileStream(filePath, FileMode.Create))
                {
                    serializer.WriteObject(fs, characters);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving characters: ({ex.Message})");
            }
        }
    }
}
