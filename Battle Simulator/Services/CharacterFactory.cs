using Battle_Simulator;
using System;
using System.Collections.Generic;

namespace battle_simulator
{
    public static class CharacterFactory
    {
        /// <summary>
        /// Factory Pattern: centralises character instantiation based on type string,
        /// decoupling object creation from BattleEngine and CharacterRepository.
        /// </summary>
        public static Character CreateCharacter(string type, int id, string name, int health, int attack, int defence)
        {
            Character character;
            switch (type.ToLower())
            {
                case "knight":
                    character = new Knight();
                    break;
                case "archer":
                    character = new Archer();
                    break;
                case "mage":
                    character = new Mage();
                    break;
                case "assassin":
                    character = new Assassin();
                    break;
                default:
                    character = new Knight(); // Safe fallback to Knight if an unrecognised character type is supplied
                    break;
            }
            character.Id = id;
            character.Name = name;
            character.Type = type;
            character.Health = health;
            character.MaxHealth = health;
            character.AttackPower = attack;
            character.Defence = defence;

            return character;
        }

        public static List<Character> GetDefaultCharacters()
        {
            return new List<Character>
            {
                CreateCharacter("Knight", 101, "Brandon", 120, 20, 12),
                CreateCharacter("Archer", 102, "Luna", 95, 22, 8),
                CreateCharacter("Mage", 103, "Eldric", 85, 25, 6),
                CreateCharacter("Assassin", 104, "Selene", 80, 28, 5)
            };
        }
    }

}
